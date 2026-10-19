<template>
  <header class="app-header">
    <div class="header-content">
      <h1><span>Board</span></h1>

      <div class="header-actions">
        <button type="button"
                class="start-sprint-btn"
                @click="isSprintDialogVisible = true">
          <span class="sprint-icon">▶</span>
          Start Sprint
        </button>

        <ProjectViewNav />
      </div>
    </div>
  </header>

  <div v-if="!boardId" class="board-notice">
    <h2>No sprint selected</h2>
    <p>
      Start a sprint to create a new, empty board.
      Backlog tasks will not appear here until they are assigned to a sprint.
    </p>
  </div>

  <main v-else class="board" id="board">
    <TaskBoard title="To Do"
               status="todo"
               v-model="todoTasks"
               :task-count="todoTasks.length"
               @change="event => handleTaskChange(event, 'toDo')">
      <template #default="{ task }">
        <TaskCard :task="task" />
      </template>
    </TaskBoard>

    <TaskBoard title="In Progress"
               status="inprogress"
               v-model="inProgressTasks"
               :task-count="inProgressTasks.length"
               @change="event => handleTaskChange(event, 'inProgress')">
      <template #default="{ task }">
        <TaskCard :task="task" />
      </template>
    </TaskBoard>

    <TaskBoard title="In Review"
               status="review"
               v-model="reviewTasks"
               :task-count="reviewTasks.length"
               @change="event => handleTaskChange(event, 'review')">
      <template #default="{ task }">
        <TaskCard :task="task" />
      </template>
    </TaskBoard>

    <TaskBoard title="Done"
               status="done"
               v-model="doneTasks"
               :task-count="doneTasks.length"
               @change="event => handleTaskChange(event, 'done')">
      <template #default="{ task }">
        <TaskCard :task="task" />
      </template>
    </TaskBoard>

  </main>

  <div v-if="isAddTaskVisible">
    <AddTaskForm @close="closeAddTaskForm"
                 @save="addNewTask" />
  </div>

  <SprintStartDialog v-model="isSprintDialogVisible"
                     :error-message="sprintError"
                     @start="handleSprintStart" />

  <div class="toast" id="toast"></div>
</template>


<script setup lang="ts">
  import { ref, computed, watch, onMounted } from 'vue'
  import axios from 'axios'
  import { useRoute, useRouter } from 'vue-router'
  import AddTaskForm from '@/components/tasks/AddTaskForm.vue'
  import TaskBoard from '@/components/tasks/TaskBoard.vue'
  import TaskCard from '@/components/tasks/TaskCard.vue'
  import { useTaskStore } from '@/stores/taskStore'
  import ProjectViewNav from '@/components/ProjectViewNav.vue'
  import SprintStartDialog from '@/components/sprints/SprintStartDialog.vue'
  import type { Task } from '@/models/Task'
  import type { SprintConfiguration } from '@/models/SprintConfiguration'

  const route = useRoute()
  const router = useRouter()
  const taskStore = useTaskStore()

  const isAddTaskVisible = ref(false)
  const isSprintDialogVisible = ref(false)
  const sprintError = ref('')

  const projectId = computed(() => Number(route.params.projectId))

  // Read the selected sprint from the URL
  const boardId = computed<number | null>(() => {
    const value = route.query.boardId

    if (typeof value !== 'string') {
      return null
    }

    const parsed = Number(value)

    return Number.isInteger(parsed) && parsed > 0
      ? parsed
      : null
  })

  const todoTasks = ref<Task[]>([])
  const inProgressTasks = ref<Task[]>([])
  const reviewTasks = ref<Task[]>([])
  const doneTasks = ref<Task[]>([])

  function clearBoardColumns() {
    todoTasks.value = []
    inProgressTasks.value = []
    reviewTasks.value = []
    doneTasks.value = []
  }

  function syncBoardColumns() {
    todoTasks.value = taskStore.tasks.filter(task => task.taskDetails?.status === 'toDo')
    inProgressTasks.value = taskStore.tasks.filter(task => task.taskDetails?.status === 'inProgress')
    reviewTasks.value = taskStore.tasks.filter(task => task.taskDetails?.status === 'review')
    doneTasks.value = taskStore.tasks.filter(task => task.taskDetails?.status === 'done')
  }

  function showAddTask() {
    isAddTaskVisible.value = true
  }

  function closeAddTaskForm() {
    isAddTaskVisible.value = false
  }

  function addNewTask() {
    // Logic to add a new task goes here
    closeAddTaskForm()
  }

  let initializedProjectId: number | null = null

  // Load tasks whenever the selected sprint or project changes
  watch(
    [projectId, boardId],
    async ([selectedProjectId, selectedBoardId]) => {
      clearBoardColumns()

      if (
        !Number.isInteger(selectedProjectId) ||
        selectedProjectId <= 0
      ) {
        return
      }

      // Fetch boards on initial load or when switching projects
      if (initializedProjectId !== selectedProjectId) {
        initializedProjectId = selectedProjectId

        try {
          const response = await axios.get(
            `/api/projects/${selectedProjectId}/boards`,
            { withCredentials: true }
          )

          const boards = response.data as {
            boardId: number
            status: string | null
          }[]

          // Prefer active sprint, otherwise use default board
          const selectedBoard = boards.find(
            board => board.status?.toLowerCase() === 'active'
          ) ?? boards.find(
            board => board.status?.toLowerCase() === 'default'
          )

          if (!selectedBoard) {
            const query = { ...route.query }
            delete query.boardId

            if (route.query.boardId !== undefined) {
              await router.replace({ query })
            }

            return
          }

          if (selectedBoardId !== selectedBoard.boardId) {
            await router.replace({
              query: {
                ...route.query,
                boardId: String(selectedBoard.boardId)
              }
            })

            // Watcher runs again with new boardId 
            return
          }
        } catch (error) {
          initializedProjectId = null
          console.error('Failed to select the active board:', error)
          clearBoardColumns()
          return
        }
      }

      // No board selected, don't fetch tasks
      if (selectedBoardId === null) {
        return
      }

      try {
        await taskStore.fetchTasks(
          selectedProjectId,
          selectedBoardId
        )

        syncBoardColumns()
      } catch (error) {
        console.error('Failed to load sprint tasks:', error)
        clearBoardColumns()
      }
    },
    { immediate: true }
  )

  async function handleTaskChange(
    event: {
      added?: { element: Task; newIndex: number }
      moved?: { element: Task; oldIndex: number; newIndex: number }
      removed?: { element: Task; oldIndex: number }
    },
    newStatus: 'toDo' | 'inProgress' | 'review' | 'done'
  ) {
    if (boardId.value !== null && event.added) {
      const task = event.added.element
      const previousStatus = task.taskDetails?.status ?? 'toDo'

      if (previousStatus !== newStatus) {
        try {
          await taskStore.updateTask(task.taskId, {
            title: task.title,
            description: task.description,
            taskDetails: {
              ...task.taskDetails,
              status: newStatus,
              priority: task.taskDetails?.priority ?? 'low',
              taskType: task.taskDetails?.taskType ?? 'task'
            },
            assigneeIds: task.assignments?.map(assignment => assignment.userId) ?? []
          })

          const storedTask = taskStore.tasks.find(item => item.taskId === task.taskId)

          if (storedTask) {
            storedTask.taskDetails = { ...storedTask.taskDetails, status: newStatus }
          }

          task.taskDetails = { ...task.taskDetails, status: newStatus }

          syncBoardColumns()
        } catch (error) {
          console.error('Failed to update task status:', error)

          // Reload the currently selected sprint after a failed update.
          try {
            await taskStore.fetchTasks(projectId.value, boardId.value)
            syncBoardColumns()
          } catch (reloadError) {
            console.error('Failed to reload sprint tasks:', reloadError)
            clearBoardColumns()
          }
        }
      }
    }
  }

  async function handleSprintStart(configuration: SprintConfiguration)
  {
    sprintError.value = ''

    try {
      const response = await axios.post(
        `/api/projects/${projectId.value}/boards`,
        configuration,
        { withCredentials: true }
      )

      const newBoardId = Number(response.data.boardId)

      if (!Number.isInteger(newBoardId) || newBoardId <= 0) {
        throw new Error(
          'The server created the sprint but did not return a valid boardId.'
        )
      }

      console.log('Sprint created:', response.data)

      // Select the new sprint in the URL
      await router.replace({
        query: {
          ...route.query,
          boardId: String(newBoardId)
        }
      })

      isSprintDialogVisible.value = false
    } catch (error: unknown) {
      console.error('Failed to create or open sprint:', error)

      if (axios.isAxiosError(error)) {
        sprintError.value =
          error.response?.data?.message ??
          'Unable to create the sprint. Please try again.'
      } else {
        sprintError.value =
          error instanceof Error
            ? error.message
            : 'Unable to create the sprint. Please try again.'
      }
    }
  }
</script>

<style scoped>
  .app-header {
    background: #161c2c;
    border-bottom: 1px solid #2e3856;
    position: relative;
    z-index: 10;
  }

  .header-content {
    display: flex;
    justify-content: space-between;
    align-items: center;
    gap: 16px;
    width: 100%;
    max-width: 1600px;
    margin: 0 auto;
    padding: 18px 32px;
    box-sizing: border-box;
  }

    .header-content h1 {
      margin: 0;
      font-size: 22px;
      font-weight: 600;
      flex-shrink: 0;
    }

      .header-content h1 span {
        color: #8b7cf6;
        font-weight: bold;
      }

  .header-actions {
    display: flex;
    align-items: center;
    justify-content: flex-end;
    gap: 12px;
    min-width: 0;
  }

  .add-task-btn {
    background: linear-gradient(135deg, #8b7cf6, #6f5cf0);
    color: #fff;
    border: none;
    padding: 10px 20px;
    border-radius: 8px;
    font-size: 14px;
    font-weight: 600;
    white-space: nowrap;
    cursor: pointer;
    box-shadow: 0 4px 14px rgba(139, 124, 246, 0.5);
    transition: box-shadow 0.25s ease;
  }

    .add-task-btn:hover {
      transform: translateY(-2px);
      box-shadow: 0 6px 18px rgba(139, 124, 246, 0.5);
    }

  .board {
    display: flex;
    flex-direction: row;
    gap: 16px;
    padding: 24px 32px;
    width: 100%;
    margin: 0;
    box-sizing: border-box;
    overflow-x: auto;
    align-items: flex-start;
    overscroll-behavior-x: contain;
    -webkit-overflow-scrolling: touch;
  }

  .btn-primary {
    background: linear-gradient(135deg, #8b7cf6, #6f5cf0);
    color: #fff;
  }

    .btn-primary:hover {
      transform: translateY(-2px);
    }

  .btn-secondary {
    background: transparent;
    color: #9aa4c2;
    border: 1px solid #2e3856;
  }

    .btn-secondary:hover {
      color: #eef1f8;
      border-color: #9aa4c2;
    }

  .toast {
    position: fixed;
    bottom: 26px;
    left: 50%;
    transform: translateX(-50%) translateY(20px);
    background: #232b45;
    border: 1px solid #232b45;
    color: #eef1f8;
    padding: 12px 22px;
    border-radius: 10px;
    font-size: 13.5px;
    box-shadow: 0 8px 24px rgba(0, 0, 0, 0.35);
    opacity: 0;
    pointer-events: none;
    transition: all 0.25s ease;
  }

    .toast.show {
      opacity: 1;
      transform: translateX(-50%) translateY(0);
    }

  .start-sprint-btn {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    gap: 8px;
    padding: 10px 16px;
    border: 1px solid rgba(139, 124, 246, 0.5);
    border-radius: 8px;
    background: linear-gradient(135deg, #8b7cf6, #6f5cf0);
    color: #fff;
    font-size: 14px;
    font-weight: 600;
    white-space: nowrap;
    cursor: pointer;
    transition: transform 0.2s ease, box-shadow 0.2s ease;
  }

    .start-sprint-btn:hover {
      transform: translateY(-1px);
      box-shadow: 0 4px 14px rgba(139, 124, 246, 0.35);
    }

  .sprint-icon {
    font-size: 11px;
  }

  .board-notice {
    margin: 24px 32px;
    padding: 32px;
    border: 1px solid #2e3856;
    border-radius: 12px;
    background: #161c2c;
    color: #eef1f8;
  }

    .board-notice h2 {
      margin: 0 0 12px;
      font-size: 20px;
    }

    .board-notice p {
      margin: 0;
      color: #9aa4c2;
      line-height: 1.6;
    }

  /* Smaller tablets and phones */
  @media (max-width: 768px) {
    .header-content {
      padding: 14px 16px;
      gap: 10px;
      flex-wrap: wrap;
    }

    .app-header h1 {
      font-size: 20px;
    }

    .board {
      padding: 20px 16px;
      gap: 12px;
    }

    .board-notice {
      margin: 20px 16px;
      padding: 24px;
    }
  }

  /* Narrow phones */
  @media (max-width: 400px) {
    .header-content {
      padding: 12px;
      gap: 8px;
    }

    .app-header h1 {
      font-size: 18px;
    }

    .board {
      padding: 16px 12px;
      gap: 10px;
    }

    .add-task-btn {
      padding: 8px 10px;
      font-size: 12px;
    }

    .start-sprint-btn {
      padding: 8px 10px;
      font-size: 12px;
    }
  }
</style>

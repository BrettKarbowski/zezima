<template>
  <header class="app-header">
    <div class="header-content">
      <h1><span>Board</span></h1>

      <div class="header-actions">
        <button
          v-if="boardId !== null && selectedBoardStatus === 'active'"
          type="button"
          class="end-sprint-btn"
          :disabled="isEndingSprint"
          @click="isEndSprintDialogVisible = true"
        >
          End Sprint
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

  <EndSprintDialog
    v-model="isEndSprintDialogVisible"
    :completed-task-count="completedTaskCount"
    :unfinished-task-count="unfinishedTaskCount"
    :loading="isEndingSprint"
    :error="sprintEndError"
    @confirm="endSprint"
  />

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
  import type { Task } from '@/models/Task'
  import type { ProjectBoard } from '@/models/ProjectBoard'
  import EndSprintDialog from '@/components/sprints/EndSprintDialog.vue'

  const route = useRoute()
  const router = useRouter()
  const taskStore = useTaskStore()

  const API_BASE_URL = (
    import.meta.env.VITE_API_URL ?? ''
  ).replace(/\/$/, '')

  const isAddTaskVisible = ref(false)
  const isEndSprintDialogVisible = ref(false)
  const isEndingSprint = ref(false)
  const sprintEndError = ref('')

  const selectedBoardStatus = computed(() =>
    projectBoards.value
      .find(board => board.boardId === boardId.value)
      ?.status?.toLowerCase() ?? null
  )

  const completedTaskCount = computed(() =>
    taskStore.tasks.filter(
      task => task.taskDetails?.status === 'done'
    ).length
  )

  const unfinishedTaskCount = computed(() =>
    taskStore.tasks.filter(
      task => task.taskDetails?.status !== 'done'
    ).length
  )

  const projectId = computed(() => Number(route.params.projectId))
  const projectBoards = ref<ProjectBoard[]>([])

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
            `${API_BASE_URL}/api/projects/${selectedProjectId}/boards`,
            { withCredentials: true }
          )

          projectBoards.value = response.data

          // Prefer active sprint, otherwise use default board
          const selectedBoard = projectBoards.value.find(
            board => board.status?.toLowerCase() === 'active'
          ) ?? projectBoards.value.find(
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


  async function endSprint() {
    if (
      boardId.value === null ||
      selectedBoardStatus.value !== 'active' ||
      isEndingSprint.value
    ) {
      console.warn('Cannot end sprint:', {
        boardId: boardId.value,
        status: selectedBoardStatus.value
      })
      return
    }

    isEndingSprint.value = true
    sprintEndError.value = ''

    // Capture the current sprint ID before navigating.
    const sprintId = boardId.value

    try {
      const response = await axios.post(
        `${API_BASE_URL}/api/projects/${projectId.value}/boards/${sprintId}/end`,
        {},
        { withCredentials: true }
      )

      const defaultBoardId = Number(response.data?.defaultBoardId)

      if (!Number.isInteger(defaultBoardId) || defaultBoardId <= 0) {
        throw new Error('The server did not return a valid default board ID.')
      }

      // Update the local board list after the successful API response.
      projectBoards.value = projectBoards.value.map(board =>
        board.boardId === sprintId
          ? { ...board, status: 'completed' }
          : board
      )

      // Close the dialog and navigate to the default board.
      isEndSprintDialogVisible.value = false

      await router.replace({
        name: route.name ?? 'Board',
        params: route.params,
        query: {
          ...route.query,
          boardId: String(defaultBoardId)
        }
      })
    } catch (error: unknown) {
      console.error('Failed to end sprint:', error)

      sprintEndError.value = axios.isAxiosError(error)
        ? error.response?.data?.message ?? 'Unable to end the sprint.'
        : error instanceof Error
          ? error.message
          : 'Unable to end the sprint.'
    } finally {
      isEndingSprint.value = false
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

  .end-sprint-btn {
    background: linear-gradient(135deg, #c94b5b, #a92f45);
    color: #fff;
    border: none;
    padding: 10px 20px;
    border-radius: 8px;
    font-size: 14px;
    font-weight: 600;
    white-space: nowrap;
    cursor: pointer;
    box-shadow: 0 4px 14px rgba(201, 75, 91, 0.4);
    transition: background 0.25s ease, box-shadow 0.25s ease;
  }

    .end-sprint-btn:disabled {
      opacity: 0.6;
      cursor: not-allowed;
    }

  @media (hover: hover) {
    .end-sprint-btn:not(:disabled):hover {
      box-shadow: 0 6px 18px rgba(201, 75, 91, 0.5);
    }
  }

  .board {
    display: grid;
    grid-template-columns: repeat(4, minmax(0, 1fr));
    gap: 16px;
    padding: 24px 12px;
    width: 100%;
    margin: 0;
    box-sizing: border-box;
    align-items: stretch;
    min-width: 0;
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
        display: flex;
        flex-direction: row;
        padding: 20px 16px;
        gap: 12px;
        overflow-x: auto;
        align-items: flex-start;
        overscroll-behavior-x: contain;
        -webkit-overflow-scrolling: touch;
    }

    .board-notice {
      margin: 20px 16px;
      padding: 24px;
    }

    .end-sprint-btn {
      padding: 9px 14px;
      font-size: 13px;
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

    .end-sprint-btn {
      padding: 8px 10px;
      font-size: 12px;
      border-radius: 7px;
    }
  }
</style>

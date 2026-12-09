<template>

  <ResourceAccessError v-if="accessError" />

  <template v-else>
  <div class="board-page">
    <ProjectViewNav :boards="projectBoards"
                    :is-ending-sprint="isEndingSprint"
                    @end-sprint="isEndSprintDialogVisible = true" />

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

    <EndSprintDialog
      v-model="isEndSprintDialogVisible"
      :completed-task-count="completedTaskCount"
      :unfinished-task-count="unfinishedTaskCount"
      :loading="isEndingSprint"
      :error="sprintEndError"
      @confirm="endSprint"
    />

    <div class="toast" id="toast"></div>
  </div>
  </template>
</template>


<script setup lang="ts">
  import { ref, computed, watch } from 'vue'
  import axios from 'axios'
  import { useRoute, useRouter } from 'vue-router'
  import AddTaskForm from '@/components/tasks/AddTaskForm.vue'
  import TaskBoard from '@/components/tasks/TaskBoard.vue'
  import TaskCard from '@/components/tasks/TaskCard.vue'
  import { useTaskStore } from '@/stores/taskStore'
  import ProjectViewNav from '@/components/ProjectViewNav.vue'
  import ResourceAccessError from '@/components/ResourceAccessError.vue'
  import type { Task } from '@/models/Task'
  import type { ProjectBoard } from '@/models/ProjectBoard'
  import EndSprintDialog from '@/components/sprints/EndSprintDialog.vue'

  let initializedProjectId: number | null = null

  const route = useRoute()
  const router = useRouter()
  const taskStore = useTaskStore()
  const accessError = ref(false)

  const API_BASE_URL = (
    import.meta.env.VITE_API_URL ?? ''
  ).replace(/\/$/, '')

  function isResourceAccessError(error: unknown): boolean {
    return axios.isAxiosError(error) && [403, 404].includes(error.response?.status ?? 0)
  }

  const isEndSprintDialogVisible = ref(false)
  const isEndingSprint = ref(false)
  const sprintEndError = ref('')

  const selectedBoard = computed(() =>
    projectBoards.value.find(
      board => board.boardId === boardId.value
    ) ?? null
  )

  const selectedBoardStatus = computed(() =>
    selectedBoard.value?.status?.toLowerCase() ?? null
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
    todoTasks.value = []
    inProgressTasks.value = []
    reviewTasks.value = []
    doneTasks.value = []

    for (const task of taskStore.tasks) {
      switch (task.taskDetails?.status) {
        case 'toDo':
          todoTasks.value.push(task)
          break
        case 'inProgress':
          inProgressTasks.value.push(task)
          break
        case 'review':
          reviewTasks.value.push(task)
          break
        case 'done':
          doneTasks.value.push(task)
          break
      }
    }
  }

  // Load tasks whenever the selected sprint or project changes
  watch(
    [projectId, boardId],
    async ([selectedProjectId, selectedBoardId]) => {
      clearBoardColumns()

      // Reset access state when switching projects
      if (initializedProjectId !== selectedProjectId) {
        accessError.value = false
        projectBoards.value = []
      }

      if (
        !Number.isInteger(selectedProjectId) ||
        selectedProjectId <= 0
      ) {
        accessError.value = true
        return
      }

      // Fetch boards on initial load or when switching projects
      if (initializedProjectId !== selectedProjectId) {

        try {
          const response = await axios.get(
            `${API_BASE_URL}/api/projects/${selectedProjectId}/boards`,
            { withCredentials: true }
          )

          projectBoards.value = response.data as ProjectBoard[]
          initializedProjectId = selectedProjectId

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

          if (selectedBoardId !== selectedBoard.boardId && selectedBoardId === null) {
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

          if (isResourceAccessError(error)) {
            accessError.value = true
            return
          }

          console.error('Failed to select the active board:', error)
          clearBoardColumns()
          return
        }
      }

      // Verify that the requested board belongs to this project
      if (
        selectedBoardId !== null &&
        !projectBoards.value.some(
          board => board.boardId === selectedBoardId)

      ) {
        accessError.value = true
        return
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

        if (isResourceAccessError(error)) {
          accessError.value = true
          return
        }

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
              taskType: task.taskDetails?.taskType ?? 'task',
              labels: task.taskDetails?.labels ?? []
            },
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
    .board {
      display: flex;
      flex-direction: row;
      padding: 20px 16px;
      gap: 12px;
      overflow-x: auto;
      overflow-y: hidden;
      align-items: stretch;
      overscroll-behavior-x: contain;
      -webkit-overflow-scrolling: touch;
    }

    .board-notice {
      margin: 20px 16px;
      padding: 24px;
    }
  }

  /* Narrow phones */
  @media (max-width: 400px) {
    .board {
      padding: 16px 12px;
      gap: 10px;
    }
  }
</style>

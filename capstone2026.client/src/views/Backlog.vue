<template>
  <header class="app-header">
    <div class="header-content">
      <h1><span>Backlog</span></h1>

      <div class="header-actions">
        <button v-if="activeSprintBoardId === null"
                type="button"
                class="start-sprint-btn"
                @click="isSprintDialogVisible = true">
          <span class="sprint-icon">▶</span>
          Start Sprint
        </button>
        <ProjectViewNav />
      </div>
    </div>
  </header>

  <main class="backlog">

    <section class="backlog-header">
      <div>
        <p>
          {{ taskStore.tasks.length }}
          {{ taskStore.tasks.length === 1 ? 'task' : 'tasks' }}
        </p>
      </div>
    </section>

    <section class="task-list">
      <AddTaskForm @save="addNewTask" />

      <div
        v-for="task in paginatedTasks"
        :key="task.taskId"
        class="backlog-item"
        @click="openTask(task.taskId)">
        <div class="task-main">
          <div class="task-id">
            #{{ task.taskId }}
          </div>

          <div class="task-content">
            <div class="task-title">
              {{ task.title }}
            </div>

            <div
              v-if="task.description"
              class="task-description">
              {{ task.description }}
            </div>

            <div class="task-footer">
              <span
                v-if="task.taskDetails?.status"
                class="task-status">
                <span class="status-dot"></span>
                {{ formatStatus(task.taskDetails?.status) }}
              </span>

              <span
                v-if="task.taskDetails?.priority"
                class="task-priority">
                {{ formatPriority(task.taskDetails?.priority) }}
              </span>
            </div>
          </div>
        </div>

        <div class="task-meta">
          <div class="assignees">
            <template
              v-if="task.assignments?.length">
              <v-tooltip
                v-for="assignment in task.assignments.slice(0, 3)"
                :key="assignment.userId"
                :text="assignment.user?.username ?? 'Unknown user'">
                <template #activator="{ props }">
                  <div
                    v-bind="props"
                    class="avatar">
                    {{ getInitials(assignment.user?.username ?? '?') }}
                  </div>
                </template>
              </v-tooltip>

              <span
                v-if="task.assignments.length > 3"
                class="more-assignees">
                +{{ task.assignments.length - 3 }}
              </span>
            </template>

            <span
              v-else
              class="unassigned">
              Unassigned
            </span>
          </div>

          <div class="updated-date">
            {{ formatDate(task.lastUpdatedAt) }}
          </div>

        </div>

        <div class="task-actions" @click.stop>
          <button
            v-if="activeSprintBoardId !== null && task.boardId !== activeSprintBoardId"
            class="add-to-sprint-btn"
            type="button"
            @click="addTaskToSprint(task.taskId)">
            + Add to sprint
          </button>

          <button
            v-else-if="activeSprintBoardId !== null && task.boardId === activeSprintBoardId"
            class="remove-from-sprint-btn"
            type="button"
            :disabled="isMovingTask"
            @click="removeTaskFromSprint(task.taskId)">
            Remove from sprint
          </button>
        </div>
      </div>

      <div
        v-if="taskStore.tasks.length === 0"
        class="empty-state">
        <v-icon
          icon="mdi-clipboard-text-outline"
          size="48" />

        <h2>Backlog is empty</h2>

        <p>
          Tasks added to this project will appear here.
        </p>
      </div>

    </section>

    <div
      v-if="pageCount > 1"
      class="pagination-wrapper">
      <v-pagination
        v-model="page"
        :length="pageCount"
        :total-visible="5"
        rounded="circle"
        active-color="#8b7cf6"/>
    </div>

  </main>

  <SprintStartDialog v-model="isSprintDialogVisible"
                   :error-message="sprintError"
                   @start="handleSprintStart" />
</template>

<script setup lang="ts">
  import { ref, computed, onMounted } from 'vue'
  import { useRoute, useRouter } from 'vue-router'
  import AddTaskForm from '@/components/tasks/AddTaskForm.vue'
  import { useTaskStore } from '@/stores/taskStore'
  import ProjectViewNav from '@/components/ProjectViewNav.vue'
  import axios from 'axios'
  import SprintStartDialog from '@/components/sprints/SprintStartDialog.vue'
  import type { Task } from '@/models/Task'
  import type { SprintConfiguration } from '@/models/SprintConfiguration'

  const route = useRoute()
  const router = useRouter()
  const taskStore = useTaskStore()

  const API_BASE_URL = (
    import.meta.env.VITE_API_URL ?? ''
  ).replace(/\/$/, '')

  const isSprintDialogVisible = ref(false)
  const sprintError = ref('')

  const defaultBoardId = ref<number | null>(null)
  const activeSprintBoardId = ref<number | null>(null)
  const isMovingTask = ref(false)

  const projectId = Number(route.params.projectId)

  const page = ref(1)

  const itemsPerPage = 10

  const pageCount = computed(() =>
    Math.ceil(taskStore.tasks.length / itemsPerPage)
  )

  const paginatedTasks = computed(() => {
    const start = (page.value - 1) * itemsPerPage

    return taskStore.tasks.slice(
      start,
      start + itemsPerPage
    )
  })

  async function handleSprintStart(configuration: SprintConfiguration)
  {
    sprintError.value = ''

    try {
      const response = await axios.post(
        `${API_BASE_URL}/api/projects/${projectId}/boards`,
        configuration,
        { withCredentials: true }
      )

      const newBoardId = Number(response.data.boardId)

      if (!Number.isInteger(newBoardId) || newBoardId <= 0) {
        throw new Error('The server did not return a valid boardId.')
      }

      console.log('Sprint created:', response.data)

      isSprintDialogVisible.value = false

      // Navigate to newly created board
      await router.push({
        name: 'Board',
        params: { projectId },
        query: { boardId: String(newBoardId) }
      })
    } catch (error: unknown) {
      console.error('Failed to start sprint:', error)

      sprintError.value = axios.isAxiosError(error)
        ? error.response?.data?.message ?? 'Unable to start the sprint.'
        : error instanceof Error
          ? error.message
          : 'Unable to start the sprint.'
    }
  }

  async function loadActiveSprint() {
    try {
      const response = await axios.get(
        `${API_BASE_URL}/api/projects/${projectId}/boards`,
        { withCredentials: true }
      )

      const boards = response.data as {
        boardId: number
        status: string | null
      }[]

      const activeSprint = boards.find(
        board => board.status?.toLowerCase() === 'active'
      )

      const defaultBoard = boards.find(
        board => board.status?.toLowerCase() === 'default'
      )

      activeSprintBoardId.value = activeSprint?.boardId ?? null
      defaultBoardId.value = defaultBoard?.boardId ?? null
    } catch (error) {
      console.error('Failed to load active sprint:', error)
    }
  }

  async function addTaskToSprint(taskId: number) {
    if (activeSprintBoardId.value === null || isMovingTask.value) {
      return
    }

    isMovingTask.value = true

    try {
      await axios.patch(
        `${API_BASE_URL}/api/tasks/${taskId}/board`,
        JSON.stringify(activeSprintBoardId.value),
        { withCredentials: true, headers: { 'Content-Type': 'application/json'} }
      )

      // Refresh the specific task within the backlog
      const task = taskStore.tasks.find(
        task => task.taskId === taskId
      )

      if (task) {
        task.boardId = activeSprintBoardId.value
      }
    } catch (error) {
      console.error('Failed to add task to sprint:', error)
    } finally {
      isMovingTask.value = false
    }
  }

  async function removeTaskFromSprint(taskId: number) {
    if (defaultBoardId.value === null || activeSprintBoardId.value === null || isMovingTask.value) {
      return
    }

    isMovingTask.value = true

    try {
      await axios.patch(
        `${API_BASE_URL}/api/tasks/${taskId}/board`,
        JSON.stringify(defaultBoardId.value),
        {
          withCredentials: true,
          headers: { 'Content-Type': 'application/json' }
        }
      )

      // Keep the task visible in the backlog and update its board assignment
      const task = taskStore.tasks.find(
        task => task.taskId === taskId
      )

      if (task) {
        task.boardId = defaultBoardId.value
      }
    } catch (error) {
      console.error('Failed to remove task from sprint:', error)
    } finally {
      isMovingTask.value = false
    }
  }

  async function addNewTask(task: {
    title: string
    description: string
    taskDetails: {
      priority: string
    }
  }) {
    try {
      await taskStore.createTask(projectId, task)
    } catch (error) {
      console.error('Failed to create task:', error)
    }
  }

  function formatStatus(status: string) {
    switch (status) {
      case 'toDo':
        return 'To Do'
      case 'inProgress':
        return 'In Progress'
      case 'review':
        return 'In Review'
      case 'done':
        return 'Done'
      default:
         return status
    }
  }

  function formatPriority(priority: string) {
    if (!priority) {
      return ''
    }
    return priority.charAt(0).toUpperCase() + priority.slice(1)
  }

  function formatDate(date: string) {
    if (!date) {
      return ''
    }
    return new Date(date).toLocaleDateString()
  }

  function getInitials(username: string) {
    if (!username) {
      return '?'
    }

    return username
      .split(' ')
      .map(part => part.charAt(0))
      .join('')
      .substring(0, 2)
      .toUpperCase()
  }

  function openTask(taskId: number) {
    router.push(`/tasks/${taskId}`)
  }
  
  onMounted(async () => {
    await Promise.all([
      taskStore.fetchTasks(projectId),
      loadActiveSprint()
    ])

    console.log('First task:', taskStore.tasks[0])
    console.log('First task assignments:', taskStore.tasks[0]?.assignments)
  })
</script>

<style lang="css" scoped>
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

.backlog {
  width: 100%;
  max-width: 1600px;
  margin: 0 auto;
  padding: 28px 32px;
}

.backlog-header {
  margin-bottom: 18px;
}

.backlog-header h2 {
  font-size: 18px;
  font-weight: 600;
  margin: 0;
}

.backlog-header p {
  color: #9aa4c2;
  font-size: 12.5px;
  margin: 4px 0 0;
}

.task-list {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.backlog-item {
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px;

  background: #1a2136;
  border: 1px solid #2e3856;
  border-radius: 8px;

  padding: 16px 18px;

  transition:
    background 0.2s ease,
    border-color 0.2s ease;
}

.backlog-item:hover {
  background: #1e2640;
  border-color: #51487e;
}

.task-main {
  display: flex;
  align-items: flex-start;
  min-width: 0;
  flex: 1;
}

.task-id {
  width: 65px;
  flex-shrink: 0;

  color: #697493;
  font-size: 12px;
  padding-top: 2px;
}

.task-content {
  min-width: 0;
}

.task-title {
  color: #eef1f8;
  font-size: 14.5px;
  font-weight: 600;
  margin-bottom: 5px;

  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.task-description {
  color: #9aa4c2;
  font-size: 12.5px;
  margin-bottom: 9px;

  max-width: 800px;

  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.task-footer {
  display: flex;
  align-items: center;
  gap: 8px;
}

.task-status,
.task-priority {
  display: inline-flex;
  align-items: center;

  background: #232b45;
  border-radius: 5px;

  padding: 4px 8px;

  color: #9aa4c2;
  font-size: 11.5px;
}

.task-actions {
  display: flex;
  align-items: center;
  flex-shrink: 0;
}

.add-to-sprint-btn {
  background: #8b7cf6;
  color: #fff;
  border: none;
  border-radius: 6px;
  padding: 8px 12px;
  font-size: 12px;
  font-weight: 600;
  white-space: nowrap;
  cursor: pointer;
}

  .add-to-sprint-btn:hover {
    background: #7565ed;
  }

  .add-to-sprint-btn:disabled {
    opacity: 0.5;
    cursor: not-allowed;
  }

  .remove-from-sprint-btn {
    background: #303951;
    color: #dce2f4;
    border: 1px solid #46516e;
    border-radius: 6px;
    padding: 8px 12px;
    font-size: 12px;
    font-weight: 600;
    white-space: nowrap;
    cursor: pointer;
  }

    .remove-from-sprint-btn:hover {
      background: #3b4662;
    }

    .remove-from-sprint-btn:disabled {
      opacity: 0.5;
      cursor: not-allowed;
    }

.status-dot {
  width: 6px;
  height: 6px;
  border-radius: 50%;
  background: #8b7cf6;
  margin-right: 6px;
}

.task-meta {
  display: flex;
  align-items: center;
  gap: 20px;
  flex-shrink: 0;
}

.assignees {
  display: flex;
  align-items: center;
  min-width: 80px;
}

.avatar {
  display: flex;
  align-items: center;
  justify-content: center;

  width: 28px;
  height: 28px;

  margin-left: -5px;

  border: 2px solid #1a2136;
  border-radius: 50%;

  background: #8b7cf6;
  color: #fff;

  font-size: 10px;
  font-weight: 600;
}

.avatar:first-child {
  margin-left: 0;
}

.more-assignees {
  color: #9aa4c2;
  font-size: 11px;
  margin-left: 8px;
}

.unassigned {
  color: #697493;
  font-size: 11.5px;
}

.updated-date {
  color: #697493;
  font-size: 11.5px;
  white-space: nowrap;
}

.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  min-height: 300px;
  background: #1a2136;
  border: 1px solid #2e3856;
  border-radius: 8px;
  text-align: center;
}

.empty-state .v-icon {
  color: #697493;
  margin-bottom: 12px;
}

.empty-state h2 {
  color: #eef1f8;
  font-size: 17px;
  margin: 0 0 5px;
}

.empty-state p {
  color: #9aa4c2;
  font-size: 12.5px;
  margin: 0;
}

.pagination-wrapper {
  display: flex;
  justify-content: center;
  margin-top: 24px;
}

@media (max-width: 900px) {
  .backlog {
    padding: 24px;
  }

  .updated-date {
    display: none;
  }
}

@media (max-width: 600px) {
  .backlog {
    padding: 20px 16px;
  }

  .header-content {
    padding: 14px 16px;
  }

  .app-header h1 {
    font-size: 18px;
  }

  .add-task-btn {
    padding: 8px 14px;
    font-size: 13px;
  }

  .backlog-item {
    padding: 14px;
  }

  .task-id {
    width: 45px;
  }

  .task-description {
    display: none;
  }

  .assignees {
    display: none;
  }

  .task-meta {
    gap: 0;
  }
}

.backlog-create-task button {
    display: flex;
    margin-left: auto;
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
  }

  @media (max-width: 600px) {
      .backlog-item {
          align-items: flex-start;
          gap: 10px;
          padding: 12px;
      }
      .task-main {
          flex: 1;
          min-width: 0;
      }
      .task-id {
          width: 42px;
          flex-shrink: 0;
      }
      .task-content {
          flex: 1;
          min-width: 0;
      }
      .task-title {
          white-space: normal;
          overflow-wrap: anywhere;
      }
      .task-meta {
          flex-shrink: 0;
      }
      .task-description {
          display: none;
      }
      .assignees {
          display: none;
      }
      .updated-date {
          display: none;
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

<template>
  <ResourceAccessError v-if="accessError" />

  <template v-else>
  <ProjectViewNav :boards="projectBoards"
                  @start-sprint="isSprintDialogVisible = true" />

  <main class="backlog">
    <section class="task-list">

      <!-- Active Sprint Tasks -->
      <section v-if="activeSprintBoardId !== null"
               class="task-group">

        <div class="backlog-header">

          <div class="header-left">
            <v-icon icon="mdi-chevron-down" />
            <div>
              <h2>Active Sprint</h2>
            </div>
          </div>

          <div class="header-right">
            <p>
              {{ sprintTasks.length }} work items
            </p>
          </div>
        </div>

        <draggable v-model="sprintTasks"
                   item-key="taskId"
                   :group="{ name: 'sprint-backlog', pull: true, put: true }"
                   :animation="200"
                   ghost-class="task-ghost"
                   chosen-class="task-chosen"
                   class="backlog-task-list"
                   @change="(event: any) => handleListChange(event, 'sprint')">

          <template #item="{ element: task }">

            <div class="backlog-item"
                 @click="openTask(task.taskId)"
                 tabindex="0"
                 @keydown.enter="openTask(task.taskId)">

              <!-- Task type icon -->
              <div class="task-type">
                <v-tooltip v-if="task.taskDetails?.taskType"
                           :text="formatTaskType(task.taskDetails.taskType)">
                  <template #activator="{ props }">
                    <v-icon v-bind="props"
                            :icon="getTaskTypeIcon(task.taskDetails.taskType)"
                            :class="getTaskTypeClass(task.taskDetails.taskType)"
                            size="small" />
                  </template>
                </v-tooltip>
              </div>

              <!-- task number id -->
              <div class="task-main">
                <div class="task-id">
                  #{{ task.taskId }}
                </div>

                <!-- Task ticket title -->
                <div class="task-content">
                  <div class="task-title">
                    {{ task.title }}
                  </div>
                </div>
              </div>

              <div class="task-meta">
                <div class="task-footer">

                  <!-- Task Labels -->
                  <div class="task-labels">
                    <template v-if="task.taskDetails?.labels?.length">
                      <span v-for="label in task.taskDetails.labels"
                            :key="label"
                            class="task-label">
                        {{ label }}
                      </span>
                    </template>

                    <span v-else class="no-labels">
                      No labels
                    </span>
                  </div>

                  <!-- Task status -->
                  <span v-if="task.taskDetails?.status"
                        class="task-status">
                    <span class="status-dot"></span>
                    {{ formatStatus(task.taskDetails.status) }}
                  </span>
                </div>
              </div>


              <!-- Add or Remove task from active sprint -->
              <div class="task-actions"
                   @click.stop>
                <button v-if="activeSprintBoardId !== null && task.boardId === activeSprintBoardId"
                        class="remove-from-sprint-btn"
                        type="button"
                        :disabled="isMovingTask"
                        @click="removeTaskFromSprint(task.taskId)">

                  <span class="desktop-label">
                    <v-icon icon="mdi-minus-circle-outline" />
                    Remove
                  </span>
                  <span class="mobile-label">
                    <v-icon icon="mdi-minus-circle-outline" />
                  </span>
                </button>
              </div>
            </div>
          </template>

          <template #footer>
            <div v-if="sprintTasks.length === 0" class="empty-state">
              <v-icon icon="mdi-clipboard-text-outline" size="36" />
              <p>No tasks waiting to be scheduled.</p>
            </div>
          </template>
        </draggable>
      </section>

      

      <!-- Backlog Tasks -->
      <section class="task-group">
        <div class="backlog-header">

          <div class="header-left">
            <v-icon icon="mdi-chevron-down" />
            <div>
              <h2>Backlog</h2>
            </div>
          </div>

          <div class="header-right">
            <p>
              {{ backlogTasks.length }} work items
            </p>
          </div>
        </div>

        <draggable v-model="backlogTasks"
                   item-key="taskId"
                   :group="{ name: 'sprint-backlog', pull: true, put: true }"
                   :animation="200"
                   ghost-class="task-ghost"
                   chosen-class="task-chosen"
                   class="backlog-task-list"
                   @change="(event: any) => handleListChange(event, 'backlog')">

          <template #item="{ element: task }">

            <div class="backlog-item"
                 @click="openTask(task.taskId)"
                 tabindex="0"
                 @keydown.enter="openTask(task.taskId)">

              <!-- Task type icon -->
              <div class="task-type">
                <v-tooltip v-if="task.taskDetails?.taskType"
                           :text="formatTaskType(task.taskDetails.taskType)">

                  <template #activator="{ props }">

                    <v-icon v-bind="props"
                            :icon="getTaskTypeIcon(task.taskDetails.taskType)"
                            :class="getTaskTypeClass(task.taskDetails.taskType)"
                            size="small" />
                  </template>
                </v-tooltip>
              </div>

              <!-- task number id -->
              <div class="task-main">
                <div class="task-id">
                  #{{ task.taskId }}
                </div>

                <!-- Task ticket title -->
                <div class="task-content">
                  <div class="task-title">
                    {{ task.title }}
                  </div>
                </div>
              </div>

              <div class="task-meta">
                <div class="task-footer">

                  <!-- Task Labels -->
                  <div class="task-labels">
                    <template v-if="task.taskDetails?.labels?.length">
                      <span v-for="label in task.taskDetails.labels"
                            :key="label"
                            class="task-label">
                        {{ label }}
                      </span>
                    </template>

                    <span v-else class="no-labels">
                      No labels
                    </span>
                  </div>

                  <!-- Task status -->
                  <span v-if="task.taskDetails?.status"
                        class="task-status">
                    <span class="status-dot"></span>
                    {{ formatStatus(task.taskDetails.status) }}
                  </span>
                </div>
              </div>


              <!-- Add or Remove task from active sprint -->
              <div class="task-actions"
                   @click.stop>
                <button v-if="activeSprintBoardId !== null && task.boardId !== activeSprintBoardId"
                        class="add-to-sprint-btn"
                        type="button"
                        :disabled="isMovingTask"
                        @click="addTaskToSprint(task.taskId)">

                  <span class="desktop-label">
                    <v-icon icon="mdi-plus-circle-outline" />
                    Add
                  </span>
                  <span class="mobile-label">
                    <v-icon icon="mdi-plus-circle-outline" />
                  </span>
                </button>
              </div>
            </div>
          </template>

          <template #footer>

            <AddTaskForm @save="addNewTask" />

            <div v-if="backlogTasks.length === 0" class="empty-state">
              <v-icon icon="mdi-clipboard-text-outline" size="36" />
              <p>No tasks have been added.</p>
            </div>
          </template>
        </draggable>

      </section>

    </section>
  </main>

  <SprintStartDialog v-model="isSprintDialogVisible"
                     :error-message="sprintError"
                     @start="handleSprintStart" />
  </template>>
</template>

<script setup lang="ts">
  import { ref, computed, onMounted } from 'vue'
  import { useRoute, useRouter } from 'vue-router'
  import draggable from 'vuedraggable'
  import AddTaskForm from '@/components/tasks/AddTaskForm.vue'
  import { useTaskStore } from '@/stores/taskStore'
  import ProjectViewNav from '@/components/ProjectViewNav.vue'
  import axios from 'axios'
  import SprintStartDialog from '@/components/sprints/SprintStartDialog.vue'
  import ResourceAccessError from '@/components/ResourceAccessError.vue'
  import type { SprintConfiguration } from '@/models/SprintConfiguration'
  import type { ProjectBoard } from '@/models/ProjectBoard'
  import type { Task } from '@/models/Task'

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

  const isSprintDialogVisible = ref(false)
  const sprintError = ref('')

  const isMovingTask = ref(false)

  const projectId = Number(route.params.projectId)
  const projectBoards = ref<ProjectBoard[]>([])

  const activeSprintBoardId = computed(() =>
    projectBoards.value.find(
      board => board.status?.toLowerCase() === 'active'
    )?.boardId ?? null
  )

  const defaultBoardId = computed(() =>
    projectBoards.value.find(
      board => board.status?.toLowerCase() === 'default'
    )?.boardId ?? null
  )

  // Tasks that have NOT been assigned to the active sprint
  const backlogTasks = computed({
    get: () => taskStore.tasks.filter(task =>
      activeSprintBoardId.value === null ||
      task.boardId !== activeSprintBoardId.value
    ),

    set: (tasks: Task[]) => {
      const updatedIds = new Set(
        tasks.map(task => task.taskId)
      )

      // Preserve everything that isn't in the updated list
      const remainingTasks = taskStore.tasks.filter(
        task => !updatedIds.has(task.taskId)
      )

      taskStore.tasks = [
        ...remainingTasks,
        ...tasks
      ]
    }
  })

  // Tasks that HAVE been assigned to the active sprint
  const sprintTasks = computed({
    get: () => {
      if (activeSprintBoardId.value === null) {
        return []
      }

      return taskStore.tasks.filter(
        task => task.boardId === activeSprintBoardId.value
      )
    },

    set: (tasks: Task[]) => {
      const updatedIds = new Set(
        tasks.map(task => task.taskId)
      )

      // Preserve everything that isn't in the updated list
      const remainingTasks = taskStore.tasks.filter(
        task => !updatedIds.has(task.taskId)
      )

      taskStore.tasks = [
        ...remainingTasks,
        ...tasks
      ]
    }
  })

  const handleBacklogChange = async () => {
    const taskIds = taskStore.tasks.map(task => task.taskId)

    try {
      await axios.put(
        `${API_BASE_URL}/api/projects/${projectId}/backlog/order`,
        { taskIds },
        { withCredentials: true }
      )
    } catch (error) {
      console.error('Failed to save backlog order:', error)

      await taskStore.fetchTasks(projectId)
    }
  }

  async function handleListChange(
    event: any,
    destination: 'sprint' | 'backlog'
  ) {
    // A task was moved into another section
    if (event.added) {
      const task = event.added.element as Task

      // Determine which board the task should belong to
      const targetBoardId =
        destination === 'sprint'
          ? activeSprintBoardId.value
          : defaultBoardId.value

      if (targetBoardId === null) {
        console.error('Unable to determine destination board.')
        await taskStore.fetchTasks(projectId)
        return
      }

      // Find the task in the main store
      const storedTask = taskStore.tasks.find(
        t => t.taskId === task.taskId
      )

      if (!storedTask) {
        console.error('Could not find moved task:', task.taskId)
        return
      }

      // Remember the original assignment in case the request fails
      const originalBoardId = storedTask.boardId

      // Optimistically update the UI
      storedTask.boardId = targetBoardId

      try {
        // Persist the new board assignment
        await axios.patch(
          `${API_BASE_URL}/api/tasks/${task.taskId}/board`,
          JSON.stringify(targetBoardId),
          {
            withCredentials: true,
            headers: {
              'Content-Type': 'application/json'
            }
          }
        )

        console.log(
          `Task ${task.taskId} moved to board ${targetBoardId}`
        )

        // Save the updated task ordering
        await handleBacklogChange()

      } catch (error) {
        console.error('Failed to move task:', error)

        // Restore the previous assignment
        storedTask.boardId = originalBoardId

        // Refresh from the database
        await taskStore.fetchTasks(projectId)
      }
    }

    // A task was reordered within the same section
    else if (event.moved) {
      await handleBacklogChange()
    }
  }

  // Handle the start of a new sprint by sending a request to the API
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

  // Load project boards from the API
  async function loadProjectBoards() {
    try {
      const response = await axios.get(
        `${API_BASE_URL}/api/projects/${projectId}/boards`,
        { withCredentials: true }
      )

      projectBoards.value = response.data as ProjectBoard[]
    } catch (error) {

      if (isResourceAccessError(error)) {
        accessError.value = true
        return
      }

      console.error('Failed to load project boards:', error)
    }
  }

  // Add a task to the active sprint by updating its board assignment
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

  // Remove a task from the active sprint by updating its board assignment to the default board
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

  // Add a new task to the backlog by calling the taskStore's createTask method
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

  // Formatters and utility functions for displaying task information
  function formatTaskType(taskType: string) {
    if (!taskType) {
      return ''
    }
    return taskType.charAt(0).toUpperCase() + taskType.slice(1)
  }

  // Format the status of a task for display purposes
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

  // Get the appropriate icon for a task type
  function getTaskTypeIcon(taskType: string): string {
    switch (taskType.toLowerCase()) {
      case 'task':
        return 'mdi-checkbox-marked-outline';

      case 'bug':
        return 'mdi-bug';

      case 'feature':
        return 'mdi-lightbulb-outline';

      default:
        return 'mdi-help-circle-outline';
    }
  }

  // Get the appropriate CSS class for a task type
  function getTaskTypeClass(taskType: string): string {
    switch (taskType.toLowerCase()) {
      case 'task':
        return 'task-type-task';
      case 'bug':
        return 'task-type-bug';
      case 'feature':
        return 'task-type-feature';
      default:
        return 'task-type-unknown';
    }
  }

  // Format the priority of a task for display purposes
  function formatPriority(priority: string) {
    if (!priority) {
      return ''
    }
    return priority.charAt(0).toUpperCase() + priority.slice(1)
  }

  // Format a date string into a more readable format
  function formatDate(date: string) {
    if (!date) {
      return ''
    }
    return new Date(date).toLocaleDateString()
  }

  function openTask(taskId: number) {
    router.push(`/tasks/${taskId}`)
  }
  
  onMounted(async () => {

    // Make sure the project ID is valid
    if (!Number.isInteger(projectId) || projectId <= 0) {
      accessError.value = true
      return
    }

    try {
      await Promise.all([
        taskStore.fetchTasks(projectId),
        loadProjectBoards()
      ])

      console.log('First task:', taskStore.tasks[0])
    } catch (error) {

      if (!isResourceAccessError(error)) {
        accessError.value = true
        return
      }

      console.error('Failed to laod Backlog:', error)
    }
  })
</script>

<style lang="css" scoped>
  .backlog {
    width: 100%;
    max-width: 1600px;
    margin: 0 auto;
    padding: 28px 32px;
  }

  .backlog-header {
      display: flex;
      align-items: center;
      justify-content: space-between;
      min-height: 50px;
      padding: 12px 20px;
      background: #232b45;
      border-bottom: 1px solid #2e3856;
  }

  .header-left {
      display: flex;
      align-items: center;
      gap: 12px;
  }

  .header-left h2 {
      color: #eef1f8;
      font-size: 16px;
      margin: 0;
  }

  .header-right {
      display: flex;
      align-items: center;
      gap: 8px;
  }

  .header-right p {
      color: #9aa4c2;
      font-size: 12px;
  }

  .backlog-header p {
    color: #9aa4c2;
    font-size: 12.5px;
  }

  .task-list {
    display: flex;
    flex-direction: column;
    gap: 8px;
    padding: 12px 16px;
  }
  .mobile-label {
    display: none;
  }
  .backlog-item {
    cursor: pointer;
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 20px;
    margin-bottom: 5px;
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 8px;
    padding: 6px 7px;
    transition: background 0.2s ease, border-color 0.2s ease;
  }

    .backlog-item:hover {
      background: #232b45;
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

  .task-actions button {
    min-width: 90px;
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

  .task-labels {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    gap: 5px;
    max-width: 260px;
    min-width: 80px;
  }

  .task-label {
    display: inline-flex;
    align-items: center;
    background: #303951;
    border: 1px solid #46516e;
    border-radius: 5px;
    padding: 3px 7px;
    color: #c4baff;
    font-size: 10.5px;
    font-weight: 500;
    white-space: nowrap;
  }

  .no-labels {
    color: #697493;
    font-size: 11.5px;
  }

  .updated-date {
    color: #697493;
    font-size: 11.5px;
    white-space: nowrap;
  }

  .backlog-task-list {
      width: 100%;
      min-height: 150px;
      box-sizing: border-box;
      display: flex;
      flex-direction: column;
      gap: 5px;
      padding: 12px;
      background: #1a2136;
      border: 1px solid #2e3856;
      border-radius: 8px;
  }

  .empty-state {
      width: 100%;
      min-height: 150px;
      box-sizing: border-box;
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      text-align: center;
      background: transparent;
      border: none;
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

  .task-group {
    background: #1a2136;
    width: 100%;
    border: 1px solid #2e3856;
    border-radius: 10px;
    overflow: hidden;
    margin-bottom: 10px;
  }

.task-type {
  width: 65px;
}

.backlog-item {
    display: flex;
    align-items: center;
    justify-content: space-between;
    min-height: 58px;
    padding: 10px 20px;
    margin: 0;
    background: #1a2136;
    border: none;
    border-bottom: 1px solid #2e3856;
    border-radius: 0;
    cursor: pointer;
    transition: background 0.15s ease;
}

.backlog-item:active {
  cursor: grabbing;
}

.drag-indicator {
  display: inline-flex;
  align-items: center;
  color: #888;
  margin-right: 8px;
  cursor: grab;
}

.task-ghost {
  opacity: 0.35;
  background-color: #51cfb2;
  border: 2px dashed #51cfb2;
}

.task-chosen {
  cursor: grabbing;
  box-shadow: 0 5px 15px rgba(0, 0, 0, 0.15);
}
.task-type {
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
  width: 24px;
  height: 24px;
}
.task-type-task {
  color: #51cfb2;
}
.task-type-bug {
  color: #e55353;
}
.task-type-feature {
  color: #9775fa;
}
.task-type-unknown {
  color: #a0a0a0;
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
      padding: 10px 8px;
      width: 100%;
      margin: 0 auto;
    }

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
        display: none;
    }

    .desktop-label {
      display: none;
    }

    .mobile-label{
      display: inline;
    }

    .task-title {
      white-space: nowrap;
      overflow: hidden;
      text-overflow: ellipsis;
    }

    .task-description,
    .updated-date,
    .task-labels,
    .task-label,
    .task-actions {
      display: none;
    }
  }
</style>

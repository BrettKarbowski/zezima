<template>

  <ResourceAccessError v-if="accessError" />

  <template v-else>
  <ProjectViewNav :boards="projectBoards" />

  <main class="backlog">
    <section class="task-list">

      <!-- Archive Header -->
      <section class="backlog-header">
        <div>
          <h2>Archived Tasks</h2>
          <p>
            {{ archivedTasks.length }}
            {{ archivedTasks.length === 1 ? 'task' : 'tasks'}}
          </p>
        </div>
      </section>

      <!-- Archived Task List -->
      <div
           v-if="archivedTasks.length > 0"
           class="backlog-task-list">
        <div
             v-for="task in archivedTasks"
             :key="task.taskId"
             class="backlog-item archived-item"
             @click="openTask(task.taskId)"
             tabindex="0"
             @keydown.enter="openTask(task.taskId)">

          <!-- Task Type Icon -->
          <div class="task-type">
            <v-tooltip
                       v-if="task.taskDetails?.taskType"
                       :text="formatTaskType(task.taskDetails.taskType)">
              <template #activator="{ props }">
                <v-icon
                        v-bind="props"
                        :icon="getTaskTypeIcon(task.taskDetails.taskType)"
                        :class="getTaskTypeClass(task.taskDetails.taskType)"
                        size="small" />
              </template>
            </v-tooltip>
          </div>

          <!-- Task ID and Title -->
          <div class="task-main">
            <div class="task-id">
              #{{ task.taskId }}
            </div>

            <div class="task-content">
              <div class="task-title">
                {{ task.title }}
              </div>
            </div>
          </div>

          <!-- Task Metadata -->
          <div class="task-meta">

            <!-- Task Status -->
            <div class="task-footer">
              <span
                    v-if="task.taskDetails?.status"
                    class="task-status">
                <span class="status-dot"></span>
                {{ formatStatus(task.taskDetails.status) }}
              </span>
            </div>

            <!-- Task Labels -->
            <div class="task-labels">
              <template v-if="task.taskDetails?.labels?.length">
                <span
                      v-for="label in task.taskDetails.labels"
                      :key="label"
                      class="task-label">
                  {{ label }}
                </span>
              </template>

              <span v-else class="no-labels">
                No labels
              </span>
            </div>

            <!-- Last Updated -->
            <div class="updated-data">
              {{ formatDate(task.lastUpdatedAt) }}
            </div>
          </div>

          <!-- Archived Indicator -->
          <div
               class="task-actions"
               @click.stop>
            <span class="archived-label">
              <v-icon
                      icon="mdi-archive-outline"
                      size="small" />
              Archived
            </span>
          </div>
        </div>
      </div>

      <!-- Empty Archive State -->
      <div
           v-else-if="!taskStore.loading"
           class="empty-state">
        <v-icon icon="mdi-archive-outline" size="48" />
        <h2>No archived tasks</h2>
        <p>
          Tasks that are archived after completing a sprint
          will appear here.
        </p>
      </div>

      <!-- Loading State -->
      <div v-if="taskStore.loading" class="empty-state">
        <v-progress-circular indeterminate size="40" />
        <p>Loading archived tasks...</p>
      </div>

      <!-- Error State -->
      <div v-if="taskStore.error" class="empty-state">
        <p>{{ taskStore.error }}</p>
      </div>

    </section>
  </main>
    </template>
</template>

<script setup lang="ts">
  import { ref, onMounted } from 'vue'
  import { useRoute, useRouter } from 'vue-router'
  import axios from 'axios'

  import { useTaskStore } from '@/stores/taskStore'
  import ProjectViewNav from '@/components/ProjectViewNav.vue'
  import ResourceAccessError from '@/components/ResourceAccessError.vue'

  import type { ProjectBoard } from '@/models/ProjectBoard'
  import type { Task } from '@/models/Task'

  const route = useRoute()
  const router = useRouter()
  const taskStore = useTaskStore()
  const accessError = ref(false)

  const API_BASE_URL = (import.meta.env.VITE_API_URL ?? '').replace(/\/$/, '')
  const projectId = Number(route.params.projectId)
  const projectBoards = ref<ProjectBoard[]>([])
  const archivedTasks = ref<Task[]>([])

  function isFetchResourceAccessError(error: unknown): boolean {
    return error instanceof Error && /:\s*(403|404)\b/.test(error.message)
  }

  async function loadArchivedTasks() {
    try {
      archivedTasks.value = await taskStore.fetchArchivedTasks(projectId)
    } catch (error) {
      console.error('Failed to load archived tasks:', error)

      if (isFetchResourceAccessError(error)) {
        accessError.value = true
      }
    }
  }

  async function loadProjectBoards() {
    try {
      const response = await axios.get(`${API_BASE_URL}/api/projects/${projectId}/boards`, {
        withCredentials: true
      })

      projectBoards.value = response.data as ProjectBoard[]
    } catch (error) {
      console.error('Failed to load project boards:', error)

      if (axios.isAxiosError(error) && [403, 404].includes(error.response?.status ?? 0)) {
        accessError.value = true
      }
    }
  }

  function formatTaskType(taskType: string) {
    if (!taskType) return ''

    return taskType.charAt(0).toUpperCase() + taskType.slice(1)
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

  function getTaskTypeIcon(taskType: string): string {
    switch (taskType.toLowerCase()) {
      case 'task':
        return 'mdi-checkbox-marked-outline'
      case 'bug':
        return 'mdi-bug'
      case 'feature':
        return 'mdi-lightbulb-outline'
      default:
        return 'mdi-help-circle-outline'
    }
  }

  function getTaskTypeClass(taskType: string): string {
    switch (taskType.toLowerCase()) {
      case 'task':
        return 'task-type-task'
      case 'bug':
        return 'task-type-bug'
      case 'feature':
        return 'task-type-feature'
      default:
        return 'task-type-unknown'
    }
  }

  function formatDate(date: string) {
    if (!date) return ''

    return new Date(date).toLocaleDateString()
  }

  function openTask(taskId: number) {
    router.push(`/tasks/${taskId}`)
  }

  onMounted(async () => {

    if (!Number.isInteger(projectId) || projectId <= 0) {
      accessError.value = true
      return
    }

    accessError.value = false

    await Promise.all([
      loadArchivedTasks(),
      loadProjectBoards()
    ])
  })
</script>

<style scoped>
  .backlog {
    width: 100%;
    max-width: 1600px;
    margin: 0 auto;
    padding: 28px 32px;
  }

  .task-list {
    display: flex;
    flex-direction: column;
    gap: 8px;
    padding: 12px 16px;
  }

  .backlog-header {
    margin-bottom: 12px;
  }

  .backlog-header h2 {
    color: #eef1f8;
    font-size: 17px;
    font-weight: 600;
  }

  .backlog-header p {
    color: #9aa4c2;
    font-size: 12.5px;
  }

  .backlog-task-list {
    display: flex;
    flex-direction: column;
    gap: 5px;
  }

  .archived-item {
    cursor: pointer;
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 20px;
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 8px;
    padding: 6px 7px;
    transition: background 0.2s ease, border-color 0.2s ease;
  }

  .archived-item:hover {
    background: #1e2640;
    border-color: #51487e;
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
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }

  .task-meta {
    display: flex;
    align-items: center;
    gap: 20px;
    flex-shrink: 0;
  }

  .task-status {
    display: inline-flex;
    align-items: center;
    background: #232b45;
    border-radius: 5px;
    padding: 4px 8px;
    color: #9aa4c2;
    font-size: 11.5px;
  }

  .status-dot {
    width: 6px;
    height: 6px;
    border-radius: 50%;
    background: #8b7cf6;
    margin-right: 6px;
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

  .updated-data {
    color: #697493;
    font-size: 11.5px;
    white-space: nowrap;
  }

  .archived-label {
    display: flex;
    align-items: center;
    gap: 5px;
    color: #9aa4c2;
    font-size: 11px;
    white-space: nowrap;
  }

  .empty-state {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    min-height: 250px;
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 8px;
    text-align: center;
    padding: 20px;
  }

  .empty-state .v-icon {
    color: #697493;
    margin-bottom: 12px;
  }

  .empty-state p {
    color: #9aa4c2;
    font-size: 12.5px;
  }

  @media (max-width: 900px) {
    .updated-data {
      display: none;
    }
  }

  @media (max-width: 600px) {
    .archived-item {
      align-items: flex-start;
      gap: 10px;
      padding: 12px;
    }

    .task-type {
      display: none;
    }

    .task-id {
      width: 42px;
    }

    .task-meta {
      gap: 0;
    }

    .task-labels {
      max-width: 150px;
      min-width: 0;
    }

    .archived-label span {
      display: none;
    }
  }
</style>

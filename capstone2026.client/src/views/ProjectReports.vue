<template>

  <ResourceAccessError v-if="accessError" />

  <template v-else>
  <div class="reports-page">

    <!-- Shared project navigation -->
    <ProjectViewNav :boards="boards" />

    <v-container class="reports-container">

      <!-- Page heading -->
      <div class="reports-heading">

        <div>
          <h1>Project Overview</h1>
          <p>
            Monitor project progress, task distribution, and sprint history.
          </p>
        </div>

        <v-btn variant="outlined"
               prepend-icon="mdi-refresh"
               :loading="loading"
               :disabled="loading"
               @click="loadReports">
          Refresh
        </v-btn>

      </div>

      <!-- Loading -->
      <div v-if="loading && !hasLoaded" class="loading-state">

        <v-progress-circular indeterminate
                             color="primary"
                             size="40" />

        <p>Loading project reports...</p>

      </div>

      <!-- Error -->
      <v-alert v-if="errorMessage"
               type="error"
               variant="tonal"
               class="error-alert">
        {{ errorMessage }}
      </v-alert>

      <template v-if="hasLoaded">

        <!-- Project Metrics -->
        <section class="task-section">

          <div class="section-heading">
            <h2>Project Metrics</h2>
          </div>

          <div class="metrics-grid">

            <div v-for="metric in metricCards"
                 :key="metric.label"
                 class="metric-card">

              <div class="metric-label">
                {{ metric.label }}
              </div>

              <div class="metric-value"
                   :style="{ color: metric.color }">
                {{ metric.value }}
              </div>

              <div class="metric-description">
                {{ metric.description }}
              </div>

            </div>

          </div>

        </section>

        <!-- Completion and Task Distribution -->
        <v-row class="reports-row">

          <v-col cols="12" md="6">

            <section class="task-section full-height">

              <div class="section-heading">
                <h2>Overall Completion</h2>
              </div>

              <div class="completion-summary">

                <span class="completion-value">
                  {{ metrics.completionRate }}%
                </span>

                <span class="completion-description">
                  {{ metrics.done }} of {{ metrics.total }} tasks completed
                </span>

              </div>

              <v-progress-linear :model-value="metrics.completionRate"
                                 color="success"
                                 height="12"
                                 rounded />

              <p class="section-description">
                Completion across all project tasks, including backlog tasks.
              </p>

            </section>

          </v-col>

          <v-col cols="12" md="6">

            <section class="task-section full-height">

              <div class="section-heading">
                <h2>Task Distribution</h2>
              </div>

              <div v-if="metrics.total > 0"
                   class="distribution-list">

                <div v-for="status in taskStatusBreakdown"
                     :key="status.label"
                     class="distribution-item">

                  <div class="distribution-header">
                    <span>{{ status.label }}</span>
                    <span>{{ status.count }}</span>
                  </div>

                  <v-progress-linear :model-value="status.percentage"
                                     :color="status.color"
                                     height="8"
                                     rounded />

                </div>

              </div>

              <div v-else class="empty-text">
                No project tasks available.
              </div>

            </section>

          </v-col>

        </v-row>

        <!-- Backlog -->
        <section class="task-section">

          <div class="section-heading backlog-heading">

            <h2>Backlog</h2>

            <v-chip v-if="backlogBoard"
                    color="primary"
                    variant="tonal"
                    size="small">
              {{ backlogMetrics.total }} tasks
            </v-chip>

          </div>

          <p class="section-description backlog-description">
            Tasks assigned to the default project board.
          </p>

          <v-alert v-if="!backlogBoard"
                   type="warning"
                   variant="tonal">
            No default backlog board was found for this project.
          </v-alert>

          <div v-else>

            <div class="backlog-name">
              {{ backlogBoard.name }}
            </div>

            <div v-if="backlogMetrics.total > 0"
                 class="metrics-grid backlog-grid">

              <div v-for="status in backlogStatusBreakdown"
                   :key="status.label"
                   class="backlog-status">

                <div class="distribution-header">
                  <span>{{ status.label }}</span>
                  <span>{{ status.count }}</span>
                </div>

                <v-progress-linear :model-value="status.percentage"
                                   :color="status.color"
                                   height="8"
                                   rounded />

              </div>

            </div>

            <div v-else class="empty-text backlog-empty">
              There are currently no tasks in the backlog.
            </div>

          </div>

        </section>

        <!-- Sprint History -->
        <v-row class="reports-row">
          <v-col cols="12">

            <section class="task-section full-height">

              <div class="section-heading">
                <h2>Sprint History</h2>
              </div>

              <p class="section-description">
                Previous and current project sprints.
              </p>

              <div v-if="sprintHistory.length === 0" class="empty-text">
                No sprints available.
              </div>

              <!-- Desktop table -->
              <div v-else class="sprint-table-wrapper desktop-sprint-table">

                <v-table class="sprint-history-table" density="comfortable" hover>

                  <colgroup>
                    <col style="width: 24%" />
                    <col style="width: 23%" />
                    <col style="width: 14%" />
                    <col style="width: 22%" />
                    <col style="width: 17%" />
                  </colgroup>

                  <thead>
                    <tr>
                      <th>Sprint</th>
                      <th>Dates</th>
                      <th>Status</th>
                      <th>Completion</th>
                      <th>Actions</th>
                    </tr>
                  </thead>

                  <tbody>
                    <tr v-for="sprint in sprintHistory"
                        :key="sprint.boardId">

                      <td class="sprint-name">
                        {{ sprint.name }}
                      </td>

                      <td class="text-no-wrap">
                        {{ formatDateRange(sprint.startDate, sprint.endDate) }}
                      </td>

                      <td>
                        <v-chip size="small"
                                variant="tonal"
                                :color="getSprintColor(sprint)">
                          {{ getSprintStatus(sprint) }}
                        </v-chip>
                      </td>

                      <td>
                        <div v-if="getSprintCompletion(sprint) !== null"
                              class="sprint-progress">
                          <v-progress-linear :model-value="getSprintCompletion(sprint) ?? 0"
                                              color="success"
                                              height="7"
                                              rounded />

                          <span>
                            {{ getSprintCompletion(sprint) }}%
                          </span>
                        </div>

                        <span v-else class="empty-text">
                          Pending
                        </span>
                      </td>

                      <td class="action-cell">
                        <v-btn
                          variant="text"
                          color="primary"
                          size="small"
                          append-icon="mdi-arrow-right"
                          @click="openSprintReport(sprint.boardId)"
                        >
                          View Report
                        </v-btn>
                      </td>
                    </tr>
                  </tbody>

                </v-table>

              </div>

              <!-- Mobile sprint cards -->
              <div v-if="sprintHistory.length > 0"
                class="mobile-sprint-list">

                <div v-for="sprint in sprintHistory"
                      :key="sprint.boardId"
                      class="mobile-sprint-item">

                  <div class="mobile-sprint-header">

                    <strong>{{ sprint.name }}</strong>

                    <v-chip size="small"
                            variant="tonal"
                            :color="getSprintColor(sprint)">
                      {{ getSprintStatus(sprint) }}
                    </v-chip>

                  </div>

                  <div class="mobile-sprint-date">
                    {{ formatDateRange(sprint.startDate, sprint.endDate) }}
                  </div>

                  <div class="mobile-sprint-progress">

                    <template v-if="getSprintCompletion(sprint) !== null">

                      <div class="distribution-header">
                        <span>Completion</span>
                        <span>{{ getSprintCompletion(sprint) }}%</span>
                      </div>

                      <v-progress-linear :model-value="getSprintCompletion(sprint) ?? 0"
                                          color="success"
                                          height="7"
                                          rounded />

                    </template>

                    <span v-else class="empty-text">
                      Completion pending
                    </span>

                  </div>

                  <v-btn
                    block
                    variant="outlined"
                    color="primary"
                    class="mt-4"
                    @click="openSprintReport(sprint.boardId)"
                  >
                    View Sprint Report
                  </v-btn>

                </div>

              </div>

            </section>
          </v-col>
        </v-row>

      </template>

    </v-container>

  </div>
  </template>
</template>

<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import axios from 'axios'
  import ProjectViewNav from '@/components/ProjectViewNav.vue'
  import ResourceAccessError from '@/components/ResourceAccessError.vue'
import type { Task } from '@/models/Task'
import type { ProjectBoard } from '@/models/ProjectBoard'

interface TaskMetrics {
  total: number
  todo: number
  inProgress: number
  inReview: number
  done: number
  completionRate: number
}

const API_BASE_URL = (
  import.meta.env.VITE_API_URL ?? ''
).replace(/\/$/, '')

const route = useRoute()
  const router = useRouter()
  const accessError = ref(false)

  function isResourceAccessError(error: unknown): boolean {
    return axios.isAxiosError(error) && [403, 404].includes(error.response?.status ?? 0)
  }

const projectId = computed(() => Number(route.params.projectId))

const tasks = ref<Task[]>([])
const archivedTasks = ref<Task[]>([])
const boards = ref<ProjectBoard[]>([])

const loading = ref(false)
const hasLoaded = ref(false)
const errorMessage = ref('')

// Normalize task status values.
function getTaskStatus(task: Task): string {
  return (
    task.taskDetails?.status ?? ''
  ).toLowerCase().replace(/[\s_-]/g, '')
}

function calculateMetrics(sourceTasks: Task[]): TaskMetrics {
  const counts: TaskMetrics = {
    total: sourceTasks.length,
    todo: 0,
    inProgress: 0,
    inReview: 0,
    done: 0,
    completionRate: 0
  }

  for (const task of sourceTasks) {
    switch (getTaskStatus(task)) {
      case 'todo':
        counts.todo++
        break

      case 'inprogress':
        counts.inProgress++
        break

      case 'review':
      case 'inreview':
        counts.inReview++
        break

      case 'done':
      case 'completed':
        counts.done++
        break
    }
  }

  counts.completionRate = counts.total > 0
    ? Math.round((counts.done / counts.total) * 100)
    : 0

  return counts
}

// Archived tasks only count toward reports if they are Done.
const archivedCompletedTasks = computed(() =>
  archivedTasks.value.filter(task =>
    task.isArchived &&
    ['done', 'completed'].includes(getTaskStatus(task))
  )
)

// Combine active tasks with archived completed tasks.
// Map prevents accidentally counting the same task twice.
const reportTasks = computed(() => {
  const combined = new Map<number, Task>()

  for (const task of tasks.value) {
    combined.set(task.taskId, task)
  }

  for (const task of archivedCompletedTasks.value) {
    combined.set(task.taskId, task)
  }

  return Array.from(combined.values())
})

// Project-wide metrics include archived completed work.
const metrics = computed(() =>
  calculateMetrics(reportTasks.value)
)

// Metric cards.
const metricCards = computed(() => [
  {
    label: 'Total Tasks',
    value: metrics.value.total,
    description: 'Across the project',
    color: '#8b7cf6'
  },
  {
    label: 'Completed',
    value: metrics.value.done,
    description: 'Tasks marked Done',
    color: '#55c995'
  },
  {
    label: 'Ready to Pick Up',
    value: metrics.value.todo,
    description: 'Tasks in To Do',
    color: '#e8b65b'
  },
  {
    label: 'In Progress',
    value: metrics.value.inProgress,
    description: 'Currently being worked on',
    color: '#65a9ee'
  },
  {
    label: 'In Review',
    value: metrics.value.inReview,
    description: 'Awaiting review',
    color: '#a78bfa'
  }
])

// Project-wide task distribution.
const taskStatusBreakdown = computed(() => {
  const total = metrics.value.total

  return [
    {
      label: 'To Do',
      count: metrics.value.todo,
      color: 'warning'
    },
    {
      label: 'In Progress',
      count: metrics.value.inProgress,
      color: 'info'
    },
    {
      label: 'In Review',
      count: metrics.value.inReview,
      color: 'deep-purple'
    },
    {
      label: 'Done',
      count: metrics.value.done,
      color: 'success'
    }
  ].map(status => ({
    ...status,
    percentage: total > 0
      ? (status.count / total) * 100
      : 0
  }))
})

// Find the default board, which represents the backlog.
const backlogBoard = computed(() =>
  boards.value.find(
    board => board.status?.toLowerCase() === 'default'
  ) ?? null
)

// Tasks assigned to the backlog board.
const backlogTasks = computed(() => {
  if (!backlogBoard.value) {
    return []
  }

  return tasks.value.filter(
    task => task.boardId === backlogBoard.value!.boardId && !task.isArchived
  )
})

// Backlog metrics.
const backlogMetrics = computed(() =>
  calculateMetrics(backlogTasks.value)
)

// Backlog task distribution.
const backlogStatusBreakdown = computed(() => {
  const total = backlogMetrics.value.total

  return [
    {
      label: 'To Do',
      count: backlogMetrics.value.todo,
      color: 'warning'
    },
    {
      label: 'In Progress',
      count: backlogMetrics.value.inProgress,
      color: 'info'
    },
    {
      label: 'In Review',
      count: backlogMetrics.value.inReview,
      color: 'deep-purple'
    },
    {
      label: 'Done',
      count: backlogMetrics.value.done,
      color: 'success'
    }
  ].map(status => ({
    ...status,
    percentage: total > 0
      ? (status.count / total) * 100
      : 0
  }))
})

// Sprint history excludes the default backlog board.
const sprintHistory = computed(() =>
  boards.value
    .filter(board => board.status?.toLowerCase() !== 'default')
    .sort((a, b) => {
      const dateA = new Date(
        a.reportGeneratedAt ?? a.endDate ?? a.startDate ?? 0
      ).getTime()

      const dateB = new Date(
        b.reportGeneratedAt ?? b.endDate ?? b.startDate ?? 0
      ).getTime()

      return dateB - dateA
    })
)

  async function loadReports() {

    // Reset the access error whenever the report is loaded again
    accessError.value = false

    if (!Number.isInteger(projectId.value) || projectId.value <= 0) {
      accessError.value = true
    errorMessage.value = 'Invalid project ID.'
    return
  }

  loading.value = true
  errorMessage.value = ''

  try {
    const [taskResponse, archivedResponse, boardResponse] =
      await Promise.all([
        axios.get<Task[]>(
          `${API_BASE_URL}/api/projects/${projectId.value}/tasks`,
          { withCredentials: true }
        ),

        axios.get<Task[]>(
          `${API_BASE_URL}/api/projects/${projectId.value}/tasks/archived`,
          { withCredentials: true }
        ),

        axios.get<ProjectBoard[]>(
          `${API_BASE_URL}/api/projects/${projectId.value}/boards`,
          { withCredentials: true }
        )
      ])


    tasks.value = taskResponse.data
    archivedTasks.value = archivedResponse.data
    boards.value = boardResponse.data

    hasLoaded.value = true

  } catch (error) {
    console.error('Failed to load project reports:', error)

    if (isResourceAccessError(error)) {
      accessError.value = true
      hasLoaded.value = false
    } else {
      errorMessage.value =
        'Unable to load project reports. Please try again.'
    }

  } finally {
    loading.value = false
  }
}

function getSprintStatus(sprint: ProjectBoard): string {
  if (sprint.reportGeneratedAt) {
    return 'Report Ready'
  }

  if (sprint.status?.toLowerCase() === 'active') {
    return 'Active'
  }

  return 'Report Pending'
}

function getSprintColor(sprint: ProjectBoard): string {
  if (sprint.reportGeneratedAt) {
    return 'success'
  }

  if (sprint.status?.toLowerCase() === 'active') {
    return 'info'
  }

  return 'warning'
}

function getSprintCompletion(sprint: ProjectBoard): number | null {
  if (!sprint.reportGeneratedAt) {
    return null
  }

  return Math.min(
    100,
    Math.max(0, Number(sprint.completionRate ?? 0))
  )
}

function formatDate(date?: string | null): string {
  if (!date) {
    return ''
  }

  const normalized = date.length === 10
    ? `${date}T00:00:00`
    : date

  const parsed = new Date(normalized)

  return Number.isNaN(parsed.getTime())
    ? date
    : parsed.toLocaleDateString()
}

function formatDateRange(
  startDate?: string | null,
  endDate?: string | null
): string {
  if (startDate && endDate) {
    return `${formatDate(startDate)} – ${formatDate(endDate)}`
  }

  if (startDate) {
    return `Started ${formatDate(startDate)}`
  }

  if (endDate) {
    return `Ends ${formatDate(endDate)}`
  }

  return 'Dates not set'
}

function openSprintReport(boardId: number) {
  router.push({
    name: 'SprintReport',
    params: {
      projectId: projectId.value,
      sprintId: boardId
    }
  })
}

watch(projectId, loadReports, { immediate: true })
</script>

<style scoped>
  /* Main page */

  .reports-page {
    min-height: 100vh;
    background: #101525;
    color: #eef1f8;
  }

  .reports-container {
    width: 95%;
    max-width: 2000px;
    margin-left: auto;
    margin-right: auto;
    padding-top: 32px;
    padding-bottom: 80px;
    box-sizing: border-box;
  }

  /* Page heading */

  .reports-heading {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 20px;
    margin-bottom: 28px;
    padding: 18px 20px;
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 8px;
    box-sizing: border-box;
  }

    .reports-heading h1 {
      margin: 0;
      color: #eef1f8;
      font-size: 24px;
      font-weight: 600;
    }

    .reports-heading p {
      margin-top: 8px;
      margin-bottom: 0;
      color: #697493;
      font-size: 13px;
    }

  /* Content sections - matching Task Details */

  .task-section {
    width: 100%;
    padding: 20px;
    margin-bottom: 24px;
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 8px;
    box-sizing: border-box;
  }

  .full-height {
    height: calc(100% - 24px);
  }

  .section-heading {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    margin-bottom: 18px;
    padding-bottom: 12px;
    border-bottom: 1px solid #2e3856;
  }

    .section-heading h2 {
      margin: 0;
      color: #eef1f8;
      font-size: 18px;
      font-weight: 600;
    }

  .section-description {
    margin: 0 0 18px;
    color: #697493;
    font-size: 12px;
    line-height: 1.5;
  }

  /* Metrics */

  .metrics-grid {
    display: grid;
    grid-template-columns: repeat(5, minmax(0, 1fr));
    gap: 14px;
  }

  .metric-card {
    min-width: 0;
    padding: 16px;
    background: #161c2c;
    border: 1px solid #2e3856;
    border-radius: 8px;
    box-sizing: border-box;
  }

  .metric-label {
    color: #9aa4c2;
    font-size: 12px;
    font-weight: 600;
  }

  .metric-value {
    margin-top: 12px;
    margin-bottom: 8px;
    font-size: 30px;
    font-weight: 700;
  }

  .metric-description {
    color: #697493;
    font-size: 11px;
    line-height: 1.4;
  }

  /* Overall completion */

  .completion-summary {
    display: flex;
    align-items: baseline;
    justify-content: space-between;
    gap: 12px;
    margin-bottom: 20px;
  }

  .completion-value {
    color: #55c995;
    font-size: 32px;
    font-weight: 700;
  }

  .completion-description {
    color: #9aa4c2;
    font-size: 12px;
  }

  /* Task distribution */

  .distribution-list {
    display: flex;
    flex-direction: column;
    gap: 20px;
  }

  .distribution-item {
    width: 100%;
  }

  .distribution-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    gap: 12px;
    margin-bottom: 9px;
    color: #c2c9dc;
    font-size: 13px;
  }

  .section-description {
    color: #697493;
  }

  /* Backlog */

  .backlog-heading {
    margin-bottom: 12px;
  }

  .backlog-description {
    margin-bottom: 16px;
  }

  .backlog-name {
    margin-bottom: 18px;
    color: #eef1f8;
    font-size: 14px;
    font-weight: 600;
  }

  .backlog-grid {
    grid-template-columns: repeat(4, minmax(0, 1fr));
  }

  .backlog-status {
    min-width: 0;
    padding: 14px;
    background: #161c2c;
    border: 1px solid #2e3856;
    border-radius: 8px;
  }

  .backlog-empty {
    padding: 24px;
    background: #161c2c;
    border: 1px dashed #2e3856;
    border-radius: 8px;
    text-align: center;
  }

  /* Sprint history */

  .sprint-table-wrapper {
    width: 100%;
    overflow-x: auto;
  }

  .desktop-sprint-table {
    display: block;
  }

  .sprint-history-table {
    width: 100%;
  }

    .sprint-history-table :deep(table) {
      width: 100%;
      min-width: 900px;
      table-layout: fixed;
    }

  .sprint-table-wrapper :deep(.v-table) {
    background: transparent;
    color: #eef1f8;
  }

  .sprint-table-wrapper :deep(th) {
    color: #9aa4c2;
    font-size: 12px;
    font-weight: 600;
  }

  .sprint-table-wrapper :deep(td) {
    color: #c2c9dc;
    font-size: 13px;
  }

  .sprint-table-wrapper :deep(tbody tr:hover) {
    background: #161c2c;
  }

  /* Separate Actions from the other columns */
  .sprint-table-wrapper :deep(th:last-child),
  .sprint-table-wrapper :deep(td:last-child) {
    padding-left: 28px;
    padding-right: 20px;
    text-align: right;
  }

  .sprint-table-wrapper :deep(.action-cell .v-btn) {
    white-space: nowrap;
  }

  .sprint-name {
    color: #eef1f8 !important;
    font-weight: 600;
  }

  .sprint-progress {
    display: flex;
    align-items: center;
    gap: 10px;
    min-width: 110px;
  }

    .sprint-progress span {
      color: #c2c9dc;
      font-size: 11px;
      white-space: nowrap;
    }

  /* Mobile cards hidden by default */
  .mobile-sprint-list {
    display: none;
    flex-direction: column;
    gap: 12px;
  }

  .mobile-sprint-item {
    padding: 14px;
    background: #161c2c;
    border: 1px solid #2e3856;
    border-radius: 8px;
    min-width: 0;
  }

  /* Loading and empty states */

  .loading-state,
  .error-state {
    min-height: 300px;
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    gap: 14px;
    color: #697493;
  }

    .loading-state p {
      margin: 0;
    }

  .empty-text {
    color: #697493;
    font-size: 13px;
  }

  .error-alert {
    margin-bottom: 24px;
  }

  /* Vuetify component adjustments */

  .reports-page :deep(.v-progress-linear) {
    border-radius: 20px;
  }

  .reports-page :deep(.v-chip) {
    font-size: 11px;
  }

  .reports-page :deep(.v-alert) {
    border-radius: 8px;
  }

  /* Responsive layout */

  @media (max-width: 1100px) {
    .metrics-grid {
      grid-template-columns: repeat(3, minmax(0, 1fr));
    }

    .backlog-grid {
      grid-template-columns: repeat(2, minmax(0, 1fr));
    }
  }

  @media (max-width: 960px) {
    .reports-container {
      width: 96%;
    }

    .full-height {
      height: auto;
    }
  }

  @media (max-width: 700px) {
    /* Switch from desktop table to mobile cards */
    .desktop-sprint-table {
      display: none;
    }

    .mobile-sprint-list {
      display: flex;
    }

    .reports-container {
      width: 100%;
      padding: 24px 16px 60px;
    }

    .reports-heading {
      align-items: flex-start;
      padding: 16px;
    }

      .reports-heading h1 {
        font-size: 21px;
      }

    .metrics-grid {
      grid-template-columns: repeat(2, minmax(0, 1fr));
      gap: 10px;
    }

    .task-section {
      padding: 16px;
      margin-bottom: 18px;
    }

    .reports-row {
      margin-top: 0;
      margin-bottom: 0;
    }

    .completion-summary {
      align-items: flex-start;
      flex-direction: column;
      gap: 4px;
    }

    .section-heading h2 {
      font-size: 16px;
    }
  }

  @media (max-width: 420px) {
    .reports-heading {
      flex-direction: column;
      align-items: stretch;
    }

      .reports-heading :deep(.v-btn) {
        align-self: flex-start;
      }

    .metrics-grid,
    .backlog-grid {
      grid-template-columns: 1fr;
    }

    .metric-card {
      padding: 14px;
    }

    .metric-value {
      margin-top: 8px;
      font-size: 26px;
    }

    .task-section {
      padding: 14px;
    }

    .mobile-sprint-header {
      align-items: flex-start;
    }
  }
</style>

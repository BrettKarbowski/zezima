
<template>

  <ResourceAccessError v-if="accessError" />

  <template v-else>
  <div class="sprint-report-page">

    <ProjectViewNav :boards="boards" />

    <v-container class="sprint-report-container">

      <!-- Loading -->
      <div v-if="loading" class="loading-state">
        <v-progress-circular indeterminate
                             color="primary"
                             size="40" />
        <p>Loading sprint report...</p>
      </div>

      <!-- Error -->
      <v-alert v-else-if="errorMessage"
               type="error"
               variant="tonal"
               class="mb-6">
        {{ errorMessage }}
        <template #append>
          <v-btn variant="text" @click="loadReport">
            Retry
          </v-btn>
        </template>
      </v-alert>

      <template v-else-if="sprint">

        <!-- Header -->
        <header class="report-header">

          <div class="header-top">
            <v-btn variant="text"
                   prepend-icon="mdi-arrow-left"
                   @click="goBack">
              Back to Reports
            </v-btn>

            <v-chip :color="isFinalized ? 'success' : 'info'"
                    variant="tonal">
              {{ isFinalized ? 'Completed Sprint' : 'Active Sprint' }}
            </v-chip>
          </div>

          <div class="sprint-title">
            <div class="sprint-number">
              Sprint #{{ sprint.boardId }}
            </div>

            <h1>{{ sprint.name }}</h1>

            <div class="sprint-meta">
              <span>
                <v-icon size="15">mdi-calendar</v-icon>
                {{ formatDateRange(sprint.startDate, sprint.endDate) }}
              </span>

              <span v-if="sprint.reportGeneratedAt">
                <v-icon size="15">mdi-check-circle-outline</v-icon>
                Report generated {{ formatDate(sprint.reportGeneratedAt) }}
              </span>
            </div>
          </div>

          <div v-if="sprint.sprintGoal" class="sprint-goal">
            <div class="sprint-goal-label">Sprint Goal</div>
            <p>{{ sprint.sprintGoal }}</p>
          </div>

        </header>

        <!-- Summary metrics -->
        <section class="report-section">

          <div class="section-heading">
            <h2>Sprint Summary</h2>
          </div>

          <div class="summary-grid">

            <div class="summary-card">
              <div class="summary-label">Planned Tasks</div>
              <div class="summary-value accent">
                {{ sprintMetrics.planned }}
              </div>
              <div class="summary-description">
                Initial sprint commitment
              </div>
            </div>

            <div class="summary-card">
              <div class="summary-label">Completed</div>
              <div class="summary-value success">
                {{ sprintMetrics.completed }}
              </div>
              <div class="summary-description">
                Tasks marked Done
              </div>
            </div>

            <div class="summary-card">
              <div class="summary-label">Remaining</div>
              <div class="summary-value warning">
                {{ sprintMetrics.remaining }}
              </div>
              <div class="summary-description">
                Tasks not completed
              </div>
            </div>

            <div class="summary-card">
              <div class="summary-label">Completion Rate</div>
              <div class="summary-value success">
                {{ sprintMetrics.completionRate }}%
              </div>
              <div class="summary-description">
                Based on planned tasks
              </div>
            </div>

          </div>

        </section>

        <!-- Burndown chart -->
        <section class="report-section">

          <div class="section-heading">
            <div>
              <h2>Sprint Burndown</h2>
              <p>
                Remaining work throughout the sprint.
              </p>
            </div>
          </div>

          <div class="report-panel">

            <div v-if="chartGeometry"
                 class="burndown-chart">

              <div class="chart-legend">
                <div>
                  <span class="legend-dot actual"></span>
                  Actual Remaining
                </div>

                <div>
                  <span class="legend-dot ideal"></span>
                  Ideal Remaining
                </div>
              </div>

              <svg class="burndown-svg"
                   viewBox="0 0 900 330"
                   preserveAspectRatio="xMidYMid meet"
                   role="img"
                   aria-label="Sprint burndown chart">

                <!-- Horizontal grid lines -->
                <g v-for="tick in chartGeometry.yTicks"
                   :key="tick.value">
                  <line x1="68"
                        :y1="tick.y"
                        x2="875"
                        :y2="tick.y"
                        stroke="#2e3856"
                        stroke-width="1" />

                  <text x="55"
                        :y="tick.y + 4"
                        text-anchor="end"
                        fill="#697493"
                        font-size="12">
                    {{ tick.value }}
                  </text>
                </g>

                <!-- Chart axes -->
                <line x1="68"
                      y1="24"
                      x2="68"
                      y2="260"
                      stroke="#697493"
                      stroke-width="1" />

                <line x1="68"
                      y1="260"
                      x2="875"
                      y2="260"
                      stroke="#697493"
                      stroke-width="1" />

                <!-- Ideal burndown -->
                <polyline :points="chartGeometry.idealPoints"
                          fill="none"
                          stroke="#9aa4c2"
                          stroke-width="2"
                          stroke-dasharray="7 6" />

                <!-- Actual burndown -->
                <polyline :points="chartGeometry.actualPoints"
                          fill="none"
                          stroke="#8b7cf6"
                          stroke-width="3"
                          stroke-linejoin="round"
                          stroke-linecap="round" />

                <!-- Actual snapshot points -->
                <circle v-for="(point, index) in chartGeometry.points"
                        :key="index"
                        :cx="point.x"
                        :cy="point.y"
                        r="5"
                        fill="#8b7cf6"
                        stroke="#101525"
                        stroke-width="2" />

                <!-- X axis dates -->
                <text x="68"
                      y="286"
                      text-anchor="start"
                      fill="#9aa4c2"
                      font-size="12">
                  {{ chartGeometry.startLabel }}
                </text>

                <text x="875"
                      y="286"
                      text-anchor="end"
                      fill="#9aa4c2"
                      font-size="12">
                  {{ chartGeometry.endLabel }}
                </text>

                <text x="470"
                      y="317"
                      text-anchor="middle"
                      fill="#697493"
                      font-size="12">
                  Sprint Timeline
                </text>

              </svg>

              <div class="chart-footer">
                {{ snapshots.length }} recorded snapshots
              </div>

            </div>

            <v-alert v-else
                     type="info"
                     variant="tonal"
                     icon="mdi-chart-line">
              {{ snapshotMessage }}
            </v-alert>

          </div>

        </section>

        <!-- Status breakdown and scope changes -->
        <v-row class="report-row">

          <v-col cols="12" md="8">

            <section class="report-panel full-height">

              <div class="section-heading">
                <h2>Final Task Distribution</h2>
              </div>

              <div class="status-list">

                <div v-for="status in statusBreakdown"
                     :key="status.label"
                     class="status-item">

                  <div class="status-header">
                    <div class="status-name">
                      <span class="status-indicator"
                            :style="{ background: status.hex }"></span>

                      {{ status.label }}
                    </div>

                    <strong>{{ status.count }}</strong>
                  </div>

                  <v-progress-linear :model-value="status.percentage"
                                     :color="status.color"
                                     height="9"
                                     rounded />

                </div>

              </div>

            </section>

          </v-col>

          <v-col cols="12" md="4">

            <section class="report-panel full-height">

              <div class="section-heading">
                <h2>Scope Changes</h2>
              </div>

              <div class="scope-stat">
                <div class="scope-label">
                  <v-icon color="success">mdi-plus-circle-outline</v-icon>
                  Tasks Added
                </div>

                <strong class="success">
                  +{{ sprint.addedTaskCount ?? 0 }}
                </strong>
              </div>

              <v-divider class="scope-divider" />

              <div class="scope-stat">
                <div class="scope-label">
                  <v-icon color="error">mdi-minus-circle-outline</v-icon>
                  Tasks Removed
                </div>

                <strong class="danger">
                  -{{ sprint.removedTaskCount ?? 0 }}
                </strong>
              </div>

            </section>

          </v-col>

        </v-row>

        <!-- Completed tasks -->
        <section class="report-section">

          <div class="section-heading">
            <div>
              <h2>Completed Tasks</h2>
              <p>
                Completed work retained in this sprint's history.
              </p>
            </div>

            <v-chip color="success" variant="tonal">
              {{ completedTasks.length }} tasks
            </v-chip>
          </div>

          <div class="report-panel">

            <div v-if="completedTasks.length === 0"
                 class="empty-state">
              No completed task details are available.
            </div>

            <div v-else class="completed-task-list">

              <div v-for="task in completedTasks"
                   :key="task.taskId"
                   class="completed-task">

                <div class="completed-task-icon">
                  <v-icon color="success">
                    mdi-check-circle
                  </v-icon>
                </div>

                <div class="completed-task-info">

                  <span class="completed-task-title">
                    {{ task.title }}
                  </span>

                  <span class="completed-task-id">
                    Task #{{ task.taskId }}
                    <span v-if="task.isArchived">
                      · Archived
                    </span>
                  </span>

                </div>

                <v-chip size="small"
                        color="success"
                        variant="tonal">
                  Done
                </v-chip>

                <v-btn icon="mdi-open-in-new"
                       variant="text"
                       size="small"
                       title="Open task"
                       @click="openTask(task.taskId)" />

              </div>

            </div>

          </div>

        </section>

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

interface SprintSnapshot {
  sprintSnapshotId: number
  boardId: number
  snapshotDate: string
  totalTaskCount: number
  completedTaskCount: number
  toDoTaskCount: number
  inProgressTaskCount: number
  inReviewTaskCount: number
  remainingTaskCount: number
}

interface ChartPoint {
  x: number
  y: number
  remaining: number
  snapshotDate: string
}

const route = useRoute()
  const router = useRouter()
const accessError = ref(false)

const API_BASE_URL = (
  import.meta.env.VITE_API_URL ?? ''
).replace(/\/$/, '')

  function isResourceAccessError(error: unknown): boolean {
    return axios.isAxiosError(error) && [403, 404].includes(error.response?.status ?? 0)
  }

const projectId = computed(() => Number(route.params.projectId))
const sprintId = computed(() => Number(route.params.sprintId))

const boards = ref<ProjectBoard[]>([])
const sprint = ref<ProjectBoard | null>(null)

const activeTasks = ref<Task[]>([])
const archivedTasks = ref<Task[]>([])
const snapshots = ref<SprintSnapshot[]>([])

const loading = ref(false)
const errorMessage = ref('')
const snapshotMessage = ref(
  'No burndown snapshots are available yet.'
)

// Normalize task status.
function getTaskStatus(task: Task): string {
  return (task.taskDetails?.status ?? '')
    .toLowerCase()
    .replace(/[\s_-]/g, '')
}

// Completed tasks from this sprint.
// Archived completed tasks retain their original BoardId.
const completedTasks = computed(() => {
  const combined = new Map<number, Task>()

  for (const task of activeTasks.value) {
    if (getTaskStatus(task) === 'done') {
      combined.set(task.taskId, task)
    }
  }

  for (const task of archivedTasks.value) {
    if (
      task.isArchived &&
      task.boardId === sprintId.value &&
      getTaskStatus(task) === 'done'
    ) {
      combined.set(task.taskId, task)
    }
  }

  return Array.from(combined.values()).sort(
    (a, b) => a.title.localeCompare(b.title)
  )
})

// Tasks still associated with the sprint.
// Archived completed tasks are included, without duplication.
const sprintTasks = computed(() => {
  const combined = new Map<number, Task>()

  for (const task of activeTasks.value) {
    combined.set(task.taskId, task)
  }

  for (const task of archivedTasks.value) {
    if (
      task.isArchived &&
      task.boardId === sprintId.value &&
      getTaskStatus(task) === 'done'
    ) {
      combined.set(task.taskId, task)
    }
  }

  return Array.from(combined.values())
})

const currentTaskCounts = computed(() => {
  const counts = {
    total: sprintTasks.value.length,
    todo: 0,
    inProgress: 0,
    inReview: 0,
    done: 0
  }

  for (const task of sprintTasks.value) {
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
        counts.done++
        break
    }
  }

  return counts
})

const isFinalized = computed(() =>
  sprint.value?.reportGeneratedAt != null ||
  sprint.value?.status?.toLowerCase() === 'completed'
)

// Use saved Board metrics for finalized sprints.
// Active sprints use the current task data.
const sprintMetrics = computed(() => {
  const board = sprint.value
  const current = currentTaskCounts.value

  const completed = isFinalized.value
    ? board?.completedTaskCount ?? current.done
    : current.done

  const todo = isFinalized.value
    ? board?.toDoTaskCount ?? 0
    : current.todo

  const inProgress = isFinalized.value
    ? board?.inProgressTaskCount ?? 0
    : current.inProgress

  const inReview = isFinalized.value
    ? board?.inReviewTaskCount ?? 0
    : current.inReview

  const remaining = todo + inProgress + inReview

  const planned = board?.plannedTaskCount && board.plannedTaskCount > 0
    ? board.plannedTaskCount
    : completed + remaining

  const completionRate = isFinalized.value
    ? Number(board?.completionRate ?? (
        planned > 0 ? completed / planned * 100 : 0
      ))
    : planned > 0
      ? Math.round((completed / planned) * 100)
      : 0

  return {
    planned,
    completed,
    todo,
    inProgress,
    inReview,
    remaining,
    completionRate: Math.min(100, Math.max(0, Math.round(completionRate)))
  }
})

// Final status breakdown.
const statusBreakdown = computed(() => {
  const counts = sprintMetrics.value
  const total = counts.completed + counts.remaining

  return [
    {
      label: 'To Do',
      count: counts.todo,
      color: 'warning',
      hex: '#e8b65b'
    },
    {
      label: 'In Progress',
      count: counts.inProgress,
      color: 'info',
      hex: '#65a9ee'
    },
    {
      label: 'In Review',
      count: counts.inReview,
      color: 'deep-purple',
      hex: '#a78bfa'
    },
    {
      label: 'Done',
      count: counts.completed,
      color: 'success',
      hex: '#55c995'
    }
  ].map(status => ({
    ...status,
    percentage: total > 0
      ? status.count / total * 100
      : 0
  }))
})

// Burndown chart geometry.
const chartGeometry = computed(() => {
  const validSnapshots = snapshots.value
    .filter(snapshot =>
      Number.isFinite(new Date(snapshot.snapshotDate).getTime())
    )
    .slice()
    .sort((a, b) =>
      new Date(a.snapshotDate).getTime() -
      new Date(b.snapshotDate).getTime()
    )

  if (validSnapshots.length === 0) {
    return null
  }

  // Safely access the first and last snapshots.
  const firstSnapshot = validSnapshots[0]!
  const lastSnapshot = validSnapshots[validSnapshots.length - 1]!

  const left = 68
  const right = 875
  const top = 24
  const bottom = 260
  const width = right - left
  const height = bottom - top

  const firstDate = new Date(firstSnapshot.snapshotDate).getTime()
  const lastDate = new Date(lastSnapshot.snapshotDate).getTime()

  let startTime = sprint.value?.startDate
    ? new Date(sprint.value.startDate).getTime()
    : firstDate

  let endTime = sprint.value?.endDate
    ? new Date(sprint.value.endDate).getTime()
    : lastDate

  if (!Number.isFinite(startTime)) startTime = firstDate
  if (!Number.isFinite(endTime)) endTime = lastDate

  if (endTime <= startTime) {
    endTime = Math.max(lastDate, startTime + 86400000)
  }

  const maxValue = Math.max(
    1,
    sprint.value?.plannedTaskCount ?? 0,
    ...validSnapshots.map(snapshot =>
      Math.max(snapshot.totalTaskCount, snapshot.remainingTaskCount)
    )
  )

  const toX = (timestamp: number) =>
    left + Math.max(0, Math.min(1,
      (timestamp - startTime) / (endTime - startTime)
    )) * width

  const toY = (value: number) =>
    bottom - (Math.max(0, value) / maxValue) * height

  const points: ChartPoint[] = validSnapshots.map(snapshot => ({
    x: toX(new Date(snapshot.snapshotDate).getTime()),
    y: toY(snapshot.remainingTaskCount),
    remaining: snapshot.remainingTaskCount,
    snapshotDate: snapshot.snapshotDate
  }))

  const actualPoints = points
    .map(point => `${point.x},${point.y}`)
    .join(' ')

  const planned = sprint.value?.plannedTaskCount ??
    firstSnapshot.totalTaskCount

  const idealPoints = [
    `${left},${toY(planned)}`,
    `${right},${toY(0)}`
  ].join(' ')

  const yTicks = [maxValue, Math.round(maxValue / 2), 0]
    .filter((value, index, array) =>
      array.indexOf(value) === index
    )
    .map(value => ({
      value,
      y: toY(value)
    }))

  return {
    points,
    actualPoints,
    idealPoints,
    yTicks,
    startLabel: formatDate(
      sprint.value?.startDate ?? firstSnapshot.snapshotDate
    ),
    endLabel: formatDate(
      sprint.value?.endDate ?? lastSnapshot.snapshotDate
    )
  }
})

  async function loadReport() {

    accessError.value = false

  if (
    !Number.isInteger(projectId.value) ||
    projectId.value <= 0 ||
    !Number.isInteger(sprintId.value) ||
    sprintId.value <= 0
  ) {
    accessError.value = true
    errorMessage.value = 'Invalid project or sprint ID.'
    return
  }

  loading.value = true
  errorMessage.value = ''
  snapshots.value = []
  snapshotMessage.value = 'No burndown snapshots are available yet.'

  try {
    const [
      boardResponse,
      activeTaskResponse,
      archivedTaskResponse
    ] = await Promise.all([
      axios.get<ProjectBoard[]>(
        `${API_BASE_URL}/api/projects/${projectId.value}/boards`,
        { withCredentials: true }
      ),

      axios.get<Task[]>(
        `${API_BASE_URL}/api/projects/${projectId.value}/tasks`,
        {
          params: { boardId: sprintId.value },
          withCredentials: true
        }
      ),

      axios.get<Task[]>(
        `${API_BASE_URL}/api/projects/${projectId.value}/tasks/archived`,
        {
          params: { boardId: sprintId.value },
          withCredentials: true
        }
      )
    ])

    boards.value = boardResponse.data

    const selectedSprint = boards.value.find(
      board => board.boardId === sprintId.value
    )

    if (!selectedSprint || selectedSprint.status?.toLowerCase() === 'default')
    {
      accessError.value = true
      errorMessage.value = 'The requested sprint could not be found.'
      return
    }

    sprint.value = selectedSprint

    activeTasks.value = activeTaskResponse.data.filter(
      task => task.boardId === sprintId.value && !task.isArchived
    )

    archivedTasks.value = archivedTaskResponse.data.filter(
      task => task.boardId === sprintId.value && task.isArchived
    )

    // Snapshot endpoint is separate so the rest of the report
    // can still load before snapshot retrieval is implemented.
    try {
      const snapshotResponse = await axios.get<SprintSnapshot[]>(
        `${API_BASE_URL}/api/projects/${projectId.value}/boards/${sprintId.value}/snapshots`,
        { withCredentials: true }
      )

      snapshots.value = snapshotResponse.data
    } catch (snapshotError) {
      console.warn('Unable to load sprint snapshots:', snapshotError)

      if (isResourceAccessError(snapshotError)) {
        accessError.value = true
        return
      }

      snapshotMessage.value =
        'Burndown history is not available yet. Snapshot data will appear here once it has been recorded and the snapshots API is available.'
    }

  } catch (error) {
    console.error('Failed to load sprint report:', error)

    if (isResourceAccessError(error)) {
      accessError.value = true
    } else {
      errorMessage.value =
        'Unable to load this sprint report. Please try again.'
    }

  } finally {
    loading.value = false
  }
}

function formatDate(date?: string | null): string {
  if (!date) return 'Date not set'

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

  if (startDate) return `Started ${formatDate(startDate)}`
  if (endDate) return `Ends ${formatDate(endDate)}`

  return 'Dates not set'
}

function goBack() {
  router.push({
    name: 'ProjectReports',
    params: { projectId: projectId.value }
  })
}

function openTask(taskId: number) {
  router.push({
    name: 'TaskDetails',
    params: { taskId }
  })
}

watch(
  [projectId, sprintId],
  loadReport,
  { immediate: true }
)
</script>

<style scoped>
  .sprint-report-page {
    min-height: 100vh;
    background: #101525;
    color: #eef1f8;
  }

  .sprint-report-container {
    width: 95%;
    max-width: 2000px;
    margin: 0 auto;
    padding-top: 32px;
    padding-bottom: 80px;
    box-sizing: border-box;
  }

  /* Loading */

  .loading-state {
    min-height: 400px;
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    gap: 14px;
    color: #697493;
  }

  /* Header */

  .report-header {
    margin-bottom: 28px;
    padding: 20px;
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 8px;
  }

  .header-top {
    display: flex;
    justify-content: space-between;
    align-items: center;
    gap: 12px;
    margin-bottom: 20px;
  }

  .sprint-number {
    margin-bottom: 5px;
    color: #697493;
    font-size: 12px;
  }

  .sprint-title h1 {
    margin: 0;
    color: #eef1f8;
    font-size: 28px;
    font-weight: 600;
    overflow-wrap: anywhere;
  }

  .sprint-meta {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    gap: 16px;
    margin-top: 12px;
    color: #697493;
    font-size: 12px;
  }

    .sprint-meta span {
      display: inline-flex;
      align-items: center;
      gap: 6px;
    }

  .sprint-goal {
    margin-top: 22px;
    padding: 14px 16px;
    background: #161c2c;
    border: 1px solid #2e3856;
    border-radius: 8px;
  }

  .sprint-goal-label {
    margin-bottom: 6px;
    color: #9aa4c2;
    font-size: 12px;
    font-weight: 600;
  }

  .sprint-goal p {
    margin: 0;
    color: #c2c9dc;
    font-size: 14px;
    line-height: 1.6;
    white-space: pre-wrap;
  }

  /* Sections */

  .report-section {
    margin-bottom: 28px;
  }

  .section-heading {
    display: flex;
    justify-content: space-between;
    align-items: center;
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

    .section-heading p {
      margin: 7px 0 0;
      color: #697493;
      font-size: 12px;
    }

  /* Summary */

  .summary-grid {
    display: grid;
    grid-template-columns: repeat(4, minmax(0, 1fr));
    gap: 14px;
  }

  .summary-card {
    min-width: 0;
    padding: 18px;
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 8px;
  }

  .summary-label {
    color: #9aa4c2;
    font-size: 12px;
    font-weight: 600;
  }

  .summary-value {
    margin-top: 12px;
    margin-bottom: 8px;
    font-size: 30px;
    font-weight: 700;
  }

  .summary-description {
    color: #697493;
    font-size: 11px;
  }

  .accent {
    color: #8b7cf6;
  }

  .success {
    color: #55c995;
  }

  .warning {
    color: #e8b65b;
  }

  .danger {
    color: #ff7c89;
  }

  /* Panels */

  .report-panel {
    width: 100%;
    height: 100%;
    padding: 20px;
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 8px;
    box-sizing: border-box;
  }

  .full-height {
    min-height: 100%;
  }

  /* Chart */

  .burndown-chart {
    min-width: 0;
  }

  .chart-legend {
    display: flex;
    justify-content: flex-end;
    flex-wrap: wrap;
    gap: 20px;
    margin-bottom: 16px;
    color: #9aa4c2;
    font-size: 12px;
  }

    .chart-legend > div {
      display: flex;
      align-items: center;
      gap: 8px;
    }

  .legend-dot {
    width: 9px;
    height: 9px;
    border-radius: 50%;
  }

    .legend-dot.actual {
      background: #8b7cf6;
    }

    .legend-dot.ideal {
      background: #9aa4c2;
    }

  .burndown-svg {
    display: block;
    width: 100%;
    height: auto;
    overflow: visible;
  }

  .chart-footer {
    margin-top: 10px;
    color: #697493;
    font-size: 11px;
    text-align: right;
  }

  /* Status breakdown */

  .status-list {
    display: flex;
    flex-direction: column;
    gap: 22px;
  }

  .status-item {
    display: flex;
    flex-direction: column;
    gap: 9px;
  }

  .status-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    gap: 12px;
    color: #c2c9dc;
    font-size: 13px;
  }

    .status-header strong {
      color: #eef1f8;
    }

  .status-name {
    display: flex;
    align-items: center;
    gap: 10px;
  }

  .status-indicator {
    width: 9px;
    height: 9px;
    border-radius: 50%;
  }

  /* Scope changes */

  .scope-stat {
    display: flex;
    justify-content: space-between;
    align-items: center;
    gap: 12px;
    padding: 16px 0;
  }

    .scope-stat strong {
      font-size: 22px;
    }

  .scope-label {
    display: flex;
    align-items: center;
    gap: 9px;
    color: #c2c9dc;
    font-size: 13px;
  }

  .scope-divider {
    border-color: #2e3856;
  }

  /* Completed tasks */

  .completed-task-list {
    display: flex;
    flex-direction: column;
    gap: 10px;
  }

  .completed-task {
    display: flex;
    align-items: center;
    gap: 12px;
    min-width: 0;
    padding: 12px 14px;
    background: #161c2c;
    border: 1px solid #2e3856;
    border-radius: 8px;
  }

  .completed-task-icon {
    flex-shrink: 0;
  }

  .completed-task-info {
    display: flex;
    flex-direction: column;
    flex: 1;
    min-width: 0;
    gap: 4px;
  }

  .completed-task-title {
    color: #eef1f8;
    font-size: 13px;
    font-weight: 500;
    overflow-wrap: anywhere;
  }

  .completed-task-id {
    color: #697493;
    font-size: 11px;
  }

  .empty-state {
    padding: 24px;
    color: #697493;
    background: #161c2c;
    border: 1px dashed #2e3856;
    border-radius: 8px;
    text-align: center;
  }

  /* Vuetify */

  .sprint-report-page :deep(.v-progress-linear) {
    border-radius: 20px;
  }

  .sprint-report-page :deep(.v-alert) {
    border-radius: 8px;
  }

  /* Responsive */

  @media (max-width: 960px) {
    .sprint-report-container {
      width: 96%;
    }

    .summary-grid {
      grid-template-columns: repeat(2, minmax(0, 1fr));
    }
  }

  @media (max-width: 700px) {
    .sprint-report-container {
      width: 100%;
      padding: 22px 16px 60px;
    }

    .report-header,
    .report-panel {
      padding: 16px;
    }

    .sprint-title h1 {
      font-size: 23px;
    }

    .sprint-meta {
      flex-direction: column;
      align-items: flex-start;
      gap: 8px;
    }

    .summary-grid {
      grid-template-columns: repeat(2, minmax(0, 1fr));
      gap: 10px;
    }

    .summary-card {
      padding: 14px;
    }

    .summary-value {
      font-size: 26px;
    }

    .section-heading h2 {
      font-size: 16px;
    }

    .chart-legend {
      justify-content: flex-start;
    }
  }

  @media (max-width: 420px) {
    .sprint-report-container {
      padding: 18px 12px 48px;
    }

    .report-header,
    .report-panel {
      padding: 14px;
    }

    .summary-grid {
      grid-template-columns: 1fr;
    }

    .header-top {
      align-items: flex-start;
    }

    .completed-task {
      flex-wrap: wrap;
    }

    .completed-task-info {
      flex-basis: calc(100% - 50px);
    }

    .completed-task .v-chip {
      margin-left: 32px;
    }
  }
</style>

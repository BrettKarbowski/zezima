
<template>
  <header class="app-header">
    <div class="header-content">
      <!-- Header title and sprint information -->
      <div class="header-title">
        <h1>{{ headerTitle }}</h1>

        <div v-if="activeSprint" class="sprint-information">
          <span class="status-dot"></span>
          <span>Active Sprint</span>

          <span v-if="activeSprint.startDate && activeSprint.endDate">
            {{ formatDate(activeSprint.startDate) }}
            –
            {{ formatDate(activeSprint.endDate) }}
          </span>
        </div>
      </div>

      <!-- Navigation and actions -->
      <div class="header-actions">
        <!-- Start sprint - only visible on Backlog view -->
        <button
          v-if="currentView === 'backlog' && !activeSprint"
          type="button"
          class="start-sprint-btn"
          @click="$emit('start-sprint')">
          <span class="sprint-icon">▶</span>
          Start Sprint
        </button>

        <!-- End sprint - only visible on Board view -->
        <button
          v-if="currentView === 'board' && selectedBoardStatus === 'active'"
          type="button"
          class="end-sprint-btn"
          :disabled="isEndingSprint"
          @click="$emit('end-sprint')">
          <span class="sprint-icon">✓</span>
          End Sprint
        </button>

        <div class="project-view-nav">
          <button
            type="button"
            :class="{ active: currentView === 'board' }"
            @click="goToBoard">
            Board
          </button>

          <button
            type="button"
            :class="{ active: currentView === 'backlog' }"
            @click="goToBacklog">
            Backlog
          </button>

          <button
            type="button"
            :class="{ active: currentView === 'reports' }"
            @click="goToReports">
            Reports
          </button>
        </div>
      </div>
    </div>
  </header>
</template>

<script setup lang="ts">
  import { computed } from 'vue'
  import { useRoute, useRouter } from 'vue-router'
  import type { ProjectBoard } from '@/models/ProjectBoard'

  const props = defineProps<{
    boards: ProjectBoard[]
    isEndingSprint?: boolean
  }>()

  defineEmits<{
    (e: 'start-sprint'): void
    (e: 'end-sprint'): void
  }>()

  const route = useRoute()
  const router = useRouter()

  const projectId = computed(() => Number(route.params.projectId))

  const currentView = computed(() => {
    if (route.name === 'Backlog') return 'backlog'
    if (route.name === 'ProjectReports' || route.name === 'SprintReport' ) return 'reports'

    return 'board'
  })

  const boardId = computed(() => {
    const value = route.query.boardId

    if (typeof value !== 'string') {
      return null
    }

    const parsed = Number(value)

    return Number.isInteger(parsed) && parsed > 0
      ? parsed
      : null
  })

  const activeSprint = computed(() =>
    props.boards.find(
      board => board.status?.toLowerCase() === 'active'
    ) ?? null
  )

  const selectedBoard = computed(() =>
    props.boards.find(
      board => board.boardId === boardId.value
    ) ?? null
  )

  const selectedBoardStatus = computed(() =>
    selectedBoard.value?.status?.toLowerCase() ?? null
  )

  const headerTitle = computed(() => {
    if (currentView.value === 'backlog') {
      return 'Backlog'
    }

    if (currentView.value === 'reports') {
      return 'Reports'
    }

    return selectedBoard.value?.name ?? 'Board'
  })

  function formatDate(date: string) {
    return new Date(date).toLocaleDateString()
  }

  function goToBoard() {
    const targetBoardId =
      activeSprint.value?.boardId ??
      props.boards.find(
        board => board.status?.toLowerCase() === 'default'
      )?.boardId

    router.push({
      name: 'Board',
      params: { projectId: projectId.value },
      query: targetBoardId
        ? { boardId: String(targetBoardId) }
        : {}
    })
  }

  function goToBacklog() {
    router.push({
      name: 'Backlog',
      params: { projectId: projectId.value }
    })
  }

  function goToReports() {
    router.push({
      name: 'ProjectReports',
      params: { projectId: projectId.value }
    })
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
    width: 100%;
    max-width: 1600px;
    min-height: 86px;
    margin: 0 auto;
    padding: 18px 32px;
    box-sizing: border-box;
  }

  .header-title {
    display: flex;
    flex-direction: column;
    gap: 6px;
    min-width: 0;
  }

  .header-title h1 {
    margin: 0;
    color: #8b7cf6;
    font-size: 22px;
    font-weight: 700;
  }

  .sprint-information {
    display: flex;
    align-items: center;
    gap: 7px;
    color: #9aa4c2;
    font-size: 12px;
  }

  .status-dot {
    width: 7px;
    height: 7px;
    border-radius: 50%;
    background: #8b7cf6;
  }

  .header-actions {
    display: flex;
    align-items: center;
    justify-content: flex-end;
    gap: 12px;
    min-width: 0;
  }

  .project-view-nav {
    display: flex;
    align-items: center;
    gap: 10px;
  }

  .project-view-nav button,
  .start-sprint-btn,
  .end-sprint-btn {
    border: none;
    padding: 10px 20px;
    border-radius: 8px;
    color: #fff;
    font-size: 14px;
    font-weight: 600;
    white-space: nowrap;
    cursor: pointer;
  }

  .project-view-nav button {
    background: linear-gradient(135deg, #8b7cf6, #6f5cf0);
    box-shadow: 0 4px 14px rgba(139, 124, 246, 0.5);
  }

  .project-view-nav button.active {
    background: #5145cd;
    box-shadow: inset 0 0 0 1px rgba(255, 255, 255, 0.2);
  }

  .start-sprint-btn {
    background: linear-gradient(135deg, #8b7cf6, #6f5cf0);
  }

  .end-sprint-btn {
    background: linear-gradient(135deg, #c94b5b, #a92f45);
  }

  .end-sprint-btn:disabled {
    opacity: 0.6;
    cursor: not-allowed;
  }

  /* Tablet and mobile */
  @media (max-width: 768px) {
    .header-content {
      padding: 14px 16px;
      flex-wrap: wrap;
    }

    .header-title h1 {
        max-width: 200px;
        font-size: 18px;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
    }

    .header-actions {
      flex-wrap: wrap;
    }

    .sprint-information {
        display: none;
    }
  }

   /* narrow phones */
  @media (max-width: 400px) {
    .header-content {
      padding: 12px;
    }

    .header-title h1 {
      font-size: 18px;
    }

    .sprint-information {
        display: none;
    }

    .project-view-nav button,
    .start-sprint-btn,
    .end-sprint-btn {
      padding: 8px 10px;
      font-size: 12px;
    }
  }
</style>

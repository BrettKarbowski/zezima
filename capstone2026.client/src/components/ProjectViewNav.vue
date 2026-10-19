<template>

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
  </div>

</template>

<script setup lang="ts">
  import { computed } from 'vue'
  import { useRoute, useRouter } from 'vue-router'

  const route = useRoute()
  const router = useRouter()

  const projectId = computed(() => Number(route.params.projectId))

  const currentView = computed(() => {
    return route.name === 'Backlog' ? 'backlog' : 'board'
  })

  function goToBoard() {
    router.push({
      name: 'Board',
      params: { projectId: projectId.value },
      query: { ...(route.query.boardId ? { boardId: route.query.boardId } : {} ) }
    })
  }

  function goToBacklog() {
    router.push({
      name: 'Backlog',
      params: { projectId: projectId.value }
    })
  }
</script>

<style scoped>
  .project-view-nav {
    display: flex;
    align-items: center;
    gap: 10px;
    min-width: 0;
  }

  .project-view-nav button {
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
    transition: background 0.25s ease, box-shadow 0.25s ease;
  }

  .project-view-nav button.active {
      background: #5145cd;
      box-shadow: inset 0 0 0 1px rgba(255, 255, 255, 0.2);
  }

  /* only apply hover movement on devices with a real hover */
  @media (hover: hover) {
      .project-view-nav button:hover {
          box-shadow: 0 6px 18px rgba(139, 124, 246, 0.5);
      }
  }

  /* Tablet and mobile */
  @media (max-width: 768px) {
      .project-view-nav {
          gap: 8px;
      }
      .project-view-nav button {
          padding: 9px 14px;
          font-size: 13px;
      }
  }

  /* narrow phones */
  @media (max-width: 400px) {
      .project-view-nav {
          gap: 6px;
      }
      .project-view-nav button {
          padding: 8px 10px;
          font-size: 12px;
          border-radius: 7px;
      }
  }
</style>

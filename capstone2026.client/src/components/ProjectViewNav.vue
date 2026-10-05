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
      params: { projectId: projectId.value }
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
    gap: 20px;
  }

  .project-view-nav button {
    background: linear-gradient(135deg, #8b7cf6, #6f5cf0);
    color: #fff;
    border: none;
    padding: 10px 20px;
    border-radius: 8px;
    font-size: 14px;
    font-weight: 600;
    cursor: pointer;
    box-shadow: 0 4px 14px rgba(139, 124, 246, 0.5);
    transition: all 0.25s ease;
  }

  .project-view-nav button:hover {
    transform: translateY(-2px);
    box-shadow: 0 6px 18px rgba(139, 124, 246, 0.5);
  }
</style>

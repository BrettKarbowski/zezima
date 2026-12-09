<template>
  <div class="access-error-container">
    <v-card class="access-error-card" elevation="0">
      <v-icon icon="mdi-shield-lock-outline" size="64" color="error" />

      <h1>Unable to Access This Page</h1>

      <p>
        The page you're trying to access doesn't exist,
        or you don't have permission to view it.
      </p>

      <v-btn color="primary" @click="goToProjects">
        Return to My Projects
      </v-btn>
    </v-card>
  </div>
</template>

<script setup lang="ts">
  import { useRouter } from 'vue-router'

  const router = useRouter()

  const goToProjects = () => {
    router.push('/projects')
  }
</script>

<style scoped>
  .access-error-container {
    display: flex;
    justify-content: center;
    align-items: center;
    min-height: 65vh;
    padding: 24px;
  }

  .access-error-card {
    display: flex;
    flex-direction: column;
    align-items: center;
    text-align: center;
    gap: 20px;
    max-width: 500px;
    padding: 40px;
    background: #232b45;
    border-radius: 12px;
  }

  h1 {
    font-size: 24px;
    font-weight: 600;
    color: #ffffff;
  }

  p {
    color: #c5cbe0;
    line-height: 1.6;
  }
</style>

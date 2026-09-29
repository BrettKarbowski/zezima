<template>
  <v-app>
    <Header />

    <main class="page-content">
      <router-view />
    </main>

    <Footer />
  </v-app>
</template>

<script setup lang="ts">
  import { onMounted } from 'vue'
  import { useAuthStore } from '@/stores/authStore'
  import Header from './components/Header.vue'
  import Footer from './components/Footer.vue' 

  const authStore = useAuthStore()

  onMounted(async () => {
    await authStore.fetchCurrentUser()
  })
</script>

<style scoped>
  .page-content {
    padding-top: 70px;
    padding-bottom: 60px;
  }
</style>

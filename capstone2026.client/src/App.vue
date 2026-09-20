<template>
  <Header />

  <main class="page-content">
    <router-view />
  </main>

  <Footer />
</template>

<script setup lang="ts">
  import Header from './components/Header.vue'
  import Footer from './components/Footer.vue' 

</script>

<style scoped>
  .page-content {
    padding-top: 70px;
    padding-bottom: 60px;
  }
</style>

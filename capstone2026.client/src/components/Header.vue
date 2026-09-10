<template>
  <header>
    <p>Project Zezima</p>
    <nav>
      <router-link to="/">Home</router-link>
      <router-link to="/backlog">Backlog</router-link>
    </nav>
  </header>
</template>

<script setup lang="ts">
</script>

<style scoped>
  header {
    background-color: #f0f0f0;
    position: fixed;
    padding: 20px;
    top: 0;
    left: 0;
    width: 100%;
  }
</style>

<template>
  <main>
    <div class="home-container">
      <h1>Welcome to Project Zezima!</h1>
      <p>Project Zezima is a dashboard for managing and visualizing project progress in terms of sprints, tasks, and items.</p>
    </div>
  </main>
</template>

<script setup lang="ts">
</script>

<style scoped>

  .home-container {
      display: grid;
      place-items: center;
      height: 100vh;
  }
  button {
    justify-self: center;
    background-color: #4CAF50;
    border: none;
    color: white;
    padding: 15px 32px;
    text-align: center;
    text-decoration: none;
    display: inline-block;
    font-size: 16px;
    margin: 4px 2px;
    cursor: pointer;
  }
</style>

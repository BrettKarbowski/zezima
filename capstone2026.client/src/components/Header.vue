<template>
  <header>
    <div class="logo">
      <p>Project Zezima</p>
    </div>

    <nav>
      <router-link to="/">Home</router-link>
      <router-link to="/board">Board</router-link>
      <router-link to="/login">Login</router-link>
      <router-link to="/register">Register</router-link>
    </nav>
  </header>
</template>

<script setup lang="ts">
</script>

<style scoped>
  header {
    background: #1a2136;
    position: fixed;
    padding: 10px;
    top: 0;
    left: 0;
    width: 100%;
    height: 70px;
    z-index: 1000;
    display: flex;
    align-items: center;
    gap: 40px;
  }
  .logo p {
      color: #eef1f8;
      font-size: 20px;
      font-weight: bold;
      margin: 0;
  }
  nav {
      text-decoration: none;
      font-size: 15px;
  }
  nav a:hover {
      color: #eef1f8;
  }
</style>

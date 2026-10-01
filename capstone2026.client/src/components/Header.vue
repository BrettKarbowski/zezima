<template>
  <header>
    <div class="logo">
      <p>Zezima</p>
    </div>

    <nav>
      <div class="nav-left">
        <router-link to="/">Home</router-link>
        <router-link to="/projects">Projects</router-link>
        <router-link to="/board">Board</router-link>
        <router-link to="/backlog">Backlog</router-link>
      </div>

      <div class="nav-right">
        <!-- Show Login and Register when logged out -->
        <template v-if="!authStore.user">
          <router-link to="/login">Login</router-link>
          <router-link to="/register">Register</router-link>
        </template>

        <!-- Show username when logged in -->
        <template v-else>
          <span class="username"> Hello, 
            {{ authStore.user.username }}
          </span>

          <button class="green" @click="handleLogout">Logout</button>
        </template>
      </div>

    </nav>
  </header>
</template>

<script setup lang="ts">
  import { useAuthStore } from '@/stores/authStore'
  import { useRouter } from 'vue-router'

  const authStore = useAuthStore()
  const router = useRouter()

  async function handleLogout() {
    await authStore.logout()
    await router.push('/')
  }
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
      margin: 15px;
  }
  nav {
    display: flex;
    align-items: center;
    width: 85%;
    text-decoration: none;
    font-size: 15px;
  }
  .nav-left,
  .nav-right {
    display: flex;
    align-items: center;
    gap: 20px;
  }
  .nav-right {
    margin-left: auto;
  }
  nav a:hover {
      color: #eef1f8;
  }
  nav button {
    background: none;
    border: none;
    font-size: 15px;
    cursor: pointer;
    padding: 0;
  }
  .username {
    color: #eef1f8;
    font-weight: bold;
  }
</style>

<template>
  <header>
    <div class="logo">
      <router-link to="/" class="logo-link">
        <img src="/zezima.png" alt="Zezima logo" />
        <p>Zezima</p>
      </router-link>
    </div>

    <button
            class="hamburger"
            type="button"
            :aria-expanded="isMenuOpen"
            aria-controls="main-navigation"
            :aria-label="isMenuOpen ? 'Close navigation menu' : 'Open navigation menu'"
            @click="toggleMenu"
            >
      <span></span>
      <span></span>
      <span></span>
    </button>

    <nav
         id="main-navigation"
         :class="{ 'menu-open' : isMenuOpen }"
         >
      <div class="nav-left">
        <router-link to="/" @click="closeMenu">Home</router-link>
        <router-link v-if="authStore.user" to="/projects" @click="closeMenu">Projects</router-link>
      </div>

      <div class="nav-right">
        <template v-if="!authStore.user">
          <router-link to="/login" @click="closeMenu">Login</router-link>
          <router-link to="/register" @click="closeMenu">Register</router-link>
        </template>

        <template v-else>
          <span class="username">
            Hello, {{ authStore.user.username }}
          </span>

          <button class="green" @click="handleLogout">
            Logout
          </button>
        </template>
      </div>
    </nav>
  </header>
</template>

<script setup lang="ts">
  import { ref } from 'vue'
  import { useAuthStore } from '@/stores/authStore'
  import { useRouter } from 'vue-router'

  const authStore = useAuthStore()
  const router = useRouter()

  const isMenuOpen = ref(false)

  function toggleMenu() {
    isMenuOpen.value = !isMenuOpen.value
  }

  function closeMenu() {
    isMenuOpen.value = false
  }

  async function handleLogout() {
    closeMenu()
    await authStore.logout()
    await router.push('/')
  }
</script>

<style scoped>
  header {
    background: #1a2136;
    position: fixed;
    padding: 10px 20px;
    top: 0;
    left: 0;
    width: 100%;
    height: 70px;
    z-index: 1000;
    display: flex;
    align-items: center;
    gap: 40px;
    box-sizing: border-box;
  }
  .logo {
    flex-shrink: 0;
  }

  .logo-link {
    display: flex;
    align-items: center;
    gap: 8px;
    text-decoration: none;
  }

  .logo img {
    width: 38px;
    height: 38px;
    object-fit: contain;
    flex-shrink: 0;
  }

  .logo p {
    color: #eef1f8;
    font-size: 20px;
    font-weight: bold;
    margin: 0;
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
  nav a {
      text-decoration: none;
      white-space: nowrap;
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
    white-space: nowrap;
  }
  .hamburger {
      display: none;
  }

  @media (max-width: 768px) {
      header {
          justify-content: space-between;
          gap: 12px;
          padding: 10px 16px;
      }
      .hamburger {
          display: flex;
          flex-direction: column;
          justify-content: center;
          align-items: center;
          gap: 5px;
          width: 42px;
          height: 42px;
          padding: 8px;
          margin-left: auto;
          background: transparent;
          border: 1px solid #3a4563;
          border-radius: 8px;
          cursor: pointer;
          flex-shrink: 0;
      }
      .hamburger span {
          display: block;
          width: 22px;
          height: 2px;
          background: #eef1f8;
          border-radius: 2px;
      }
      nav {
          display: none;
          position: absolute;
          top: 70px;
          left: 0;
          width: 100%;
          padding: 16px;
          box-sizing: border-box;
          background: #1a2136;
          border-top: 1px solid #2e3856;
          border-bottom: 1px solid #2e3856;
          box-shadow: 0 8px 16px rgba(0, 0, 0, 0.25);
          flex-direction: column;
          align-items: stretch;
          gap: 20px;
      }
      nav.menu-open {
          display: flex;
      }
      .nav-left,
      .nav-right {
          display: flex;
          flex-direction: column;
          align-items: stretch;
          gap: 0;
          width: 100%;
      }
      .nav-right {
          margin-left: 0;
          padding-top: 12px;
          border-top: 1px solid #2e3856;
      }
      .nav-left a,
      .nav-right a,
      .nav-right .username,
      .nav-right button {
          display: block;
          padding: 12px 8px;
          text-align: left;
      }
      .nav-right .username {
          white-space: normal;
      }
      .nav-right button {
          color: #eef1f8;
      }
  }
</style>

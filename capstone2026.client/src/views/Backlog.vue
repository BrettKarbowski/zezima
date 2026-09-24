<template>
  <header class="app-header">
    <div class="header-content">
      <h1>Zezima <span>Backlog</span></h1>

      <button class="add-task-btn" @click="showAddTask">
        Add Task
      </button>
    </div>
  </header>

  <main class="backlog">

    <section class="backlog-header">
      <div>
        <h2>Backlog</h2>
        <p>
          {{ issueStore.issues.length }}
          {{ issueStore.issues.length === 1 ? 'issue' : 'issues' }}
        </p>
      </div>
    </section>

    <section class="issue-list">
      <div
        v-for="issue in paginatedIssues"
        :key="issue.issueId"
        class="backlog-item">
        <div class="issue-main">
          <div class="issue-id">
            #{{ issue.issueId }}
          </div>

          <div class="issue-content">
            <div class="issue-title">
              {{ issue.title }}
            </div>

            <div
              v-if="issue.description"
              class="issue-description">
              {{ issue.description }}
            </div>

            <div class="issue-footer">
              <span
                v-if="issue.status"
                class="issue-status">
                <span class="status-dot"></span>
                {{ formatStatus(issue.status) }}
              </span>

              <span
                v-if="issue.priority"
                class="issue-priority">
                {{ formatPriority(issue.priority) }}
              </span>
            </div>
          </div>
        </div>

        <div class="issue-meta">
          <div class="assignees">
            <template
              v-if="issue.assignments?.length">
              <v-tooltip
                v-for="user in issue.assignments.slice(0, 3)"
                :key="user.userId"
                :text="user.username">
                <template #activator="{ props }">
                  <div
                    v-bind="props"
                    class="avatar">
                    {{ getInitials(user.username) }}
                  </div>
                </template>
              </v-tooltip>

              <span
                v-if="issue.assignments.length > 3"
                class="more-assignees">
                +{{ issue.assignments.length - 3 }}
              </span>
            </template>

            <span
              v-else
              class="unassigned">
              Unassigned
            </span>
          </div>

          <div class="updated-date">
            {{ formatDate(issue.lastUpdatedAt) }}
          </div>

        </div>
      </div>

      <div
        v-if="issueStore.issues.length === 0"
        class="empty-state">
        <v-icon
          icon="mdi-clipboard-text-outline"
          size="48" />

        <h2>Backlog is empty</h2>

        <p>
          Issues added to this project will appear here.
        </p>
      </div>

    </section>

    <div
      v-if="pageCount > 1"
      class="pagination-wrapper">
      <v-pagination
        v-model="page"
        :length="pageCount"
        :total-visible="5"
        rounded="circle"
        active-color="#8b7cf6"/>
    </div>

  </main>

  <div v-if="isAddTaskVisible">
    <AddTaskForm
      @close="closeAddTaskForm"
      @save="addNewTask" />
  </div>
</template>

<script setup lang="ts">
  import { ref, computed, onMounted } from 'vue'
  import AddTaskForm from '@/components/tasks/AddTaskForm.vue'
  import { useIssueStore } from '@/stores/issueStore'

  const issueStore = useIssueStore()

  const isAddTaskVisible = ref(false)

  const page = ref(1)

  const itemsPerPage = 10

  const pageCount = computed(() =>
    Math.ceil(issueStore.issues.length / itemsPerPage)
  )

  const paginatedIssues = computed(() => {
    const start = (page.value - 1) * itemsPerPage

    return issueStore.issues.slice(
      start,
      start + itemsPerPage
    )
  })

  function showAddTask() {
    isAddTaskVisible.value = true
  }

  function closeAddTaskForm() {
    isAddTaskVisible.value = false
  }

  function addNewTask() {
    closeAddTaskForm()
  }

  function formatStatus(status: string) {
    switch (status) {
      case 'toDo':
        return 'To Do'
      case 'inProgress':
        return 'In Progress'
      case 'review':
        return 'In Review'
      case 'done':
        return 'Done'
      default:
         return status
    }
  }

  function formatPriority(priority: string) {
    if (!priority) {
      return ''
    }
    return priority.charAt(0).toUpperCase() + priority.slice(1)
  }

  function formatDate(date: string) {
    if (!date) {
      return ''
    }
    return new Date(date).toLocaleDateString()
  }

  function getInitials(username: string) {
    if (!username) {
      return '?'
    }

    return username
      .split(' ')
      .map(part => part.charAt(0))
      .join('')
      .substring(0, 2)
      .toUpperCase()
  }

  onMounted(() => {
    issueStore.fetchIssues()
  })
</script>

<style lang="css" scoped>
.app-header {
  background: #161c2c;
  border-bottom: 1px solid #2e3856;
  position: relative;
  z-index: 10;
}

.header-content {
  display: flex;
  justify-content: space-between;
  align-items: center;
  width: 100%;
  max-width: 1600px;
  margin: 0 auto;
  padding: 18px 32px;
}

.app-header h1 {
  font-size: 22px;
  font-weight: 600;
}

.app-header h1 span {
  color: #8b7cf6;
  font-weight: bold;
}

.add-task-btn {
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

.add-task-btn:hover {
  transform: translateY(-2px);
  box-shadow: 0 6px 18px rgba(139, 124, 246, 0.5);
}

.backlog {
  width: 100%;
  max-width: 1600px;
  margin: 0 auto;
  padding: 28px 32px;
}

.backlog-header {
  margin-bottom: 18px;
}

.backlog-header h2 {
  font-size: 18px;
  font-weight: 600;
  margin: 0;
}

.backlog-header p {
  color: #9aa4c2;
  font-size: 12.5px;
  margin: 4px 0 0;
}

.issue-list {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.backlog-item {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px;

  background: #1a2136;
  border: 1px solid #2e3856;
  border-radius: 8px;

  padding: 16px 18px;

  transition:
    background 0.2s ease,
    border-color 0.2s ease;
}

.backlog-item:hover {
  background: #1e2640;
  border-color: #51487e;
}

.issue-main {
  display: flex;
  align-items: flex-start;
  min-width: 0;
  flex: 1;
}

.issue-id {
  width: 65px;
  flex-shrink: 0;

  color: #697493;
  font-size: 12px;
  padding-top: 2px;
}

.issue-content {
  min-width: 0;
}

.issue-title {
  color: #eef1f8;
  font-size: 14.5px;
  font-weight: 600;
  margin-bottom: 5px;

  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.issue-description {
  color: #9aa4c2;
  font-size: 12.5px;
  margin-bottom: 9px;

  max-width: 800px;

  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.issue-footer {
  display: flex;
  align-items: center;
  gap: 8px;
}

.issue-status,
.issue-priority {
  display: inline-flex;
  align-items: center;

  background: #232b45;
  border-radius: 5px;

  padding: 4px 8px;

  color: #9aa4c2;
  font-size: 11.5px;
}

.status-dot {
  width: 6px;
  height: 6px;
  border-radius: 50%;
  background: #8b7cf6;
  margin-right: 6px;
}

.issue-meta {
  display: flex;
  align-items: center;
  gap: 20px;
  flex-shrink: 0;
}

.assignees {
  display: flex;
  align-items: center;
  min-width: 80px;
}

.avatar {
  display: flex;
  align-items: center;
  justify-content: center;

  width: 28px;
  height: 28px;

  margin-left: -5px;

  border: 2px solid #1a2136;
  border-radius: 50%;

  background: #8b7cf6;
  color: #fff;

  font-size: 10px;
  font-weight: 600;
}

.avatar:first-child {
  margin-left: 0;
}

.more-assignees {
  color: #9aa4c2;
  font-size: 11px;
  margin-left: 8px;
}

.unassigned {
  color: #697493;
  font-size: 11.5px;
}

.updated-date {
  color: #697493;
  font-size: 11.5px;
  white-space: nowrap;
}

.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  min-height: 300px;
  background: #1a2136;
  border: 1px solid #2e3856;
  border-radius: 8px;
  text-align: center;
}

.empty-state .v-icon {
  color: #697493;
  margin-bottom: 12px;
}

.empty-state h2 {
  color: #eef1f8;
  font-size: 17px;
  margin: 0 0 5px;
}

.empty-state p {
  color: #9aa4c2;
  font-size: 12.5px;
  margin: 0;
}

.pagination-wrapper {
  display: flex;
  justify-content: center;
  margin-top: 24px;
}

@media (max-width: 900px) {
  .backlog {
    padding: 24px;
  }

  .updated-date {
    display: none;
  }
}

@media (max-width: 600px) {
  .backlog {
    padding: 20px 16px;
  }

  .header-content {
    padding: 14px 16px;
  }

  .app-header h1 {
    font-size: 18px;
  }

  .add-task-btn {
    padding: 8px 14px;
    font-size: 13px;
  }

  .backlog-item {
    padding: 14px;
  }

  .issue-id {
    width: 45px;
  }

  .issue-description {
    display: none;
  }

  .assignees {
    display: none;
  }

  .issue-meta {
    gap: 0;
  }
}
</style>

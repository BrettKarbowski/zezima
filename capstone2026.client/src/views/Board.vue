<template>
  <header class="app-header">
    <div class="header-content">
      <h1><span>Board</span></h1>

      <div class="header-actions">
        <ProjectViewNav />

        <button id="addTaskBtn" class="add-task-btn" @click="showAddTask">Add Task</button>
      </div>
    </div>
  </header>

  <main class="board" id="board">
    <TaskBoard title="To Do"
               status="todo"
               :tasks="todoTasks">
      <TaskCard v-for="task in todoTasks"
                :key="task.taskId"
                :task="task" />
    </TaskBoard>

    <TaskBoard title="In Progress"
               status="inprogress"
               :tasks="inProgressTasks">
      <TaskCard v-for="task in inProgressTasks"
                 :key="task.taskId"
                 :task="task" />
    </TaskBoard>

    <TaskBoard title="In Review"
               status="review"
               :tasks="reviewTasks">
      <TaskCard v-for="task in reviewTasks"
                 :key="task.taskId"
                 :task="task" />
    </TaskBoard>

    <TaskBoard title="Done"
           status="done"
           :tasks="doneTasks">
      <TaskCard v-for="task in doneTasks"
                 :key="task.taskId"
                 :task="task" />
    </TaskBoard>
  </main>

  <div v-if="isAddTaskVisible">
    <AddTaskForm @close="closeAddTaskForm"
                 @save="addNewTask" />
  </div>

  <div class="toast" id="toast"></div>
</template>

<script setup lang="ts">
  import { ref, computed, onMounted } from 'vue'
  import { useRoute, useRouter } from 'vue-router'
  import AddTaskForm from '@/components/tasks/AddTaskForm.vue'
  import TaskBoard from '@/components/tasks/TaskBoard.vue'
  import TaskCard from '@/components/tasks/TaskCard.vue'
  import { useTaskStore } from '@/stores/taskStore'
  import ProjectViewNav from '@/components/ProjectViewNav.vue'
  
  const route = useRoute()
  const router = useRouter()
  const taskStore = useTaskStore()

  const isAddTaskVisible = ref(false)

  const projectId = Number(route.params.projectId)

  const todoTasks = computed(() =>
    taskStore.tasks.filter(task => task.taskDetails?.status === "toDo")
  )

  const inProgressTasks = computed(() =>
    taskStore.tasks.filter(task => task.taskDetails?.status === "inProgress")
  )

  const reviewTasks = computed(() =>
    taskStore.tasks.filter(task => task.taskDetails?.status === "review")
  )

  const doneTasks = computed(() =>
    taskStore.tasks.filter(task => task.taskDetails?.status === "done")
  )

  function showAddTask() {
    isAddTaskVisible.value = true
  }

  function closeAddTaskForm() {
    isAddTaskVisible.value = false
  }

  function addNewTask() {
    // Logic to add a new task goes here
    closeAddTaskForm()
}

  onMounted(() => {
    taskStore.fetchTasks(projectId)
  })
</script>

<style scoped>
  /* Modify for horizontal instead of vertical */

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

  .header-actions {
    display: flex;
    align-items: center;
    gap: 12px;
  }

  .header-left {
    display: flex;
    align-items: center;
    gap: 10px;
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

  .board {
    display: flex;
    flex-direction: row;
    gap: 16px;
    padding: 24px 32px;
    width: 100%;
    margin: 0;
    box-sizing: border-box;
    overflow-x: auto;
    align-items: flex-start;
    overscroll-behavior-x: contain;
    -webkit-overflow-scrolling: touch;
  }

  .btn-primary {
    background: linear-gradient(135deg, #8b7cf6, #6f5cf0);
    color: #fff;
  }

  .btn-primary:hover {
    transform: translateY(-2px);
    }

  .btn-secondary {
    background: transparent;
    color: #9aa4c2;
    border: 1px solid #2e3856;
  }

  .btn-secondary:hover {
    color: #eef1f8;
    border-color: #9aa4c2;
    }

  .toast {
    position: fixed;
    bottom: 26px;
    left: 50%;
    transform: translateX(-50%) translateY(20px);
    background: #232b45;
    border: 1px solid #232b45;
    color: #eef1f8;
    padding: 12px 22px;
    border-radius: 10px;
    font-size: 13.5px;
    box-shadow: 0 8px 24px rgba(0, 0, 0, 0.35);
    opacity: 0;
    pointer-events: none;
    transition: all 0.25s ease;
  }

  .toast.show {
    opacity: 1;
    transform: translateX(-50%) translateY(0);
  }

  /* Smaller tablets and phones */
  @media (max-width: 768px) {
      .header-content {
          padding: 14px 16px;
          gap: 10px;
          flex-wrap: wrap;
      }
      .app-header h1 {
          font-size: 20px;
      }
      .board {
          padding: 20px 16px;
          gap: 12px;
      }
  }

  /* Narrow phones */
  @media (max-width: 400px) {
      .header-content {
          padding: 12px;
          gap: 8px;
      }
      .app-header h1 {
          font-size: 18px;
      }
      .board {
          padding: 16px 12px;
          gap: 10px;
      }
      .add-task-btn {
          padding: 8px 10px;
          font-size: 12px;
      }
  }
</style>

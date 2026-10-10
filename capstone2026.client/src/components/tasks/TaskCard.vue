<template>
  <article class="task-card"
           :class="priorityClass"
           draggable="true"
           @dragstart="handleDragStart"
           @dragend="handleDragEnd">
    <!-- Delete button -->
    <button class="task-delete"
            type="button"
            title="Delete task"
            @click="handleDelete">
      ×
    </button>

    <!-- Task title -->
    <h3 class="task-title">
      {{ task.title }}
    </h3>

    <!-- Task description -->
    <p v-if="task.description"
       class="task-description">
      {{ task.description }}
    </p>

    <!-- Task metadata -->
    <div class="task-meta">
      <span v-if="priorityName"
            class="priority-badge"
            :class="priorityName.toLowerCase()">
        {{ priorityName }}
      </span>
    </div>

  </article>
</template>

<script setup lang="ts">
  import { computed } from 'vue'
  import type { Task } from '@/models/Task'

  interface Props {
    task: Task
  }

  const props = defineProps<Props>()

  const emit = defineEmits<{
    delete: [task: Task]
    dragStart: [task: Task]
    dragEnd: [task: Task]
  }>()

  const priorityName = computed(() => {
    return props.task.taskDetails?.priority ? props.task.taskDetails.priority : "Low"
  })

  const priorityClass = computed(() => {
    if (!priorityName.value) {
      return ''
    }

    return `priority-${priorityName.value.toLowerCase()}`
  })

  function handleDelete() {
    emit('delete', props.task)
  }

  function handleDragStart(event: DragEvent) {
    if (event.dataTransfer) {
      event.dataTransfer.effectAllowed = 'move'
      event.dataTransfer.setData(
        'taskId',
        props.task.taskId.toString()
      )
    }
    emit('dragStart', props.task)
  }

  function handleDragEnd() {
    emit('dragEnd', props.task)
  }
</script>

<style scoped>
  .task-card {
    background: #232b45;
    border: 1px solid #2e3856;
    border-left: 4px solid #8b7cf6;
    border-radius: 10px;
    padding: 14px;
    cursor: grab;
    transition: all 0.25s ease;
    position: relative;
    box-sizing: border-box;
    min-width: 0;
    max-width: 100%;
    overflow-wrap: anywhere;
  }

    .task-card:hover {
      background: #2a3352;
      transform: translateY(-2px);
      box-shadow: 0 8px 24px rgba(0, 0, 0, 0.35);
    }

    .task-card:active {
      cursor: grabbing;
    }

    .task-card.priority-low {
      border-left-color: #4dabf7;
    }

    .task-card.priority-medium {
      border-left-color: #ff922b;
    }

    .task-card.priority-high {
      border-left-color: #ff6b6b;
    }

    .task-title,
    .task-description {
        overflow-wrap: anywhere;
        word-break: normal;
    }

  .task-title {
    margin: 0;
    padding-right: 24px;
    color: #eef1f8;
    font-size: 14px;
    font-weight: 600;
    line-height: 1.4;
  }

  .task-description {
    margin: 8px 0 12px;
    color: #9aa4c2;
    font-size: 12.5px;
    line-height: 1.5;
    display: -webkit-box;
    -webkit-line-clamp: 3;
    -webkit-box-orient: vertical;
    overflow: hidden;
  }

  .task-meta {
    display: flex;
    align-items: center;
    gap: 8px;
    margin-top: 10px;
  }

  .priority-badge {
    font-size: 10.5px;
    font-weight: 700;
    text-transform: uppercase;
    padding: 3px 9px;
    border-radius: 20px;
    letter-spacing: 0.4px;
  }

    .priority-badge.low {
      background: rgba(77, 171, 247, 0.15);
      color: #4dabf7;
    }

    .priority-badge.medium {
      background: rgba(255, 146, 43, 0.15);
      color: #ff922b;
    }

    .priority-badge.high {
      background: rgba(255, 107, 107, 0.15);
      color: #ff6b6b;
    }

  .task-delete {
    position: absolute;
    top: 10px;
    right: 10px;
    background: none;
    border: none;
    color: #9aa4c2;
    font-size: 18px;
    line-height: 1;
    cursor: pointer;
    opacity: 0;
    transition: all 0.25s ease;
  }

  .task-card:hover .task-delete {
    opacity: 1;
  }

  .task-delete:hover {
    color: #ff6b6b;
  }
</style>

<template>
  <section class="column">
    <div class="column-header">
      <h2>
        <span class="dot" :class="dotClass"></span>
        {{ title }}
      </h2>

      <span class="task-count">
        {{ taskCount }}
      </span>
    </div>

    <div class="task-list"
         :id="status"
         :data-status="status">
      <draggable v-model="tasks"
                 :group="{ name: 'tasks', pull: true, put: true }"
                 item-key="taskId"
                 :animation="200"
                 ghost-class="task-ghost"
                 chosen-class="task-chosen"
                 class="task-list-draggable"
                 @change="emit('change', $event)">
        <template #item="{ element }">
          <div class="task-item" data-draggable>
            <slot :task="element" />
          </div>
        </template>
      </draggable>
    </div>
  </section>
</template>

<script setup lang="ts">
  import draggable from 'vuedraggable'
  import { computed } from 'vue'
  import type { Task } from '@/models/Task'

  interface Props {
    title: string
    status: string
    taskCount?: number
    modelValue: Task[]
  }

  const props = withDefaults(defineProps<Props>(), {
    taskCount: 0
  })

  const emit = defineEmits<{
    'update:modelValue': [tasks: Task[]]
    change: [event: any]
  }>()

  const tasks = computed({
    get: () => props.modelValue,
    set: (value: Task[]) => emit('update:modelValue', value)
  })

  const dotClass = computed(() => `dot-${props.status}`)
</script>

<style scoped>
  .column {
    background: #1a2136;
    border-radius: 8px;
    border: 1px solid #2e3856;
    display: flex;
    flex-direction: column;

    min-width: 0;
    width: 100%;
    height: min(650px, calc(100dvh - 220px));
    min-height: 400px;
    flex-shrink: 1;
    overflow: hidden;
    box-sizing: border-box;
  }

  @media (max-width: 768px) {
      .column {
          width: 280px;
          min-width: 280px;
          height: 70vh;
          height: 70dvh;
          min-height: 400px;
          max-height: 700px;
          flex-shrink: 0;
      }
  }

  @media (max-width: 360px) {
      .column {
          width: 260px;
          min-height: 260px;
      }
  }

  .column-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 16px 18px;
    border-bottom: 1px solid #2e3856;
  }

    .column-header h2 {
      font-size: 15px;
      font-weight: 600;
      display: flex;
      align-items: center;
      gap: 8px;
      color: #eef1f8;
    }

  .dot {
    width: 12px;
    height: 12px;
    border-radius: 50%;
    display: inline;
  }

  .dot-todo {
    background-color: #d21404;
  }

  .dot-inprogress {
    background-color: #ff922b;
  }

  .dot-review {
    background-color: #4dabf7;
  }

  .dot-done {
    background-color: #51cf66;
  }

  .task-count {
    background: #232b45;
    color: white;
    font-size: 20px;
    font-weight: 600;
    padding: 2px 12px;
    border-radius: 50%;
  }

  .task-list {
    flex: 1;
    padding: 14px;
    display: flex;
    flex-direction: column;
    gap: 12px;
    min-height: 0;
    overflow-y: auto;
    transition: all 0.25s ease;
  }

    .task-list.drag-over {
      background: rgba(139, 124, 246, 0.08);
      border: 2px solid #8b7cf6;
      border-radius: 10px;
    }

  .task-list-draggable {
    display: flex;
    flex: 1;
    flex-direction: column;
    gap: 12px;
    min-height: 100%;
    width: 100%;
  }

  .task-ghost {
    opacity: 0.35;
  }

  .task-chosen {
    cursor: grabbing;
  }

  .task-item {
    width: 100%
  }
</style>

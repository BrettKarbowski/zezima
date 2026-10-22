<template>
  <div class="add-task">
    <button v-if="!isCreating"
            class="add-task-trigger"
            type="button"
            @click="startCreating">
      <span class="plus">+</span>
      Add a task
    </button>

    <div v-else class="add-task-editor">
      <input ref="titleInput"
             v-model="title"
             type="text"
             placeholder="Enter a task title"
             maxlength="60"
             aria-label="New task title"
             @keydown.enter.prevent="saveTask"
             @keydown.esc="cancelCreating" />

      <div class="actions">
        <button class="save-btn"
                type="button"
                :disabled="!title.trim()"
                @click="saveTask">
          Add
        </button>

        <button class="cancel-btn"
                type="button"
                @click="cancelCreating">
          Cancel
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
  import { nextTick, ref } from 'vue'

  const emit = defineEmits<{
    close: []
    save: [task: {
      title: string
      description: string
      taskDetails: {
        priority: string
      }
    }]
  }>()

  const isCreating = ref(false)
  const title = ref('')
  const titleInput = ref<HTMLInputElement | null>(null)

  function startCreating() {
    isCreating.value = true

    nextTick(() => {
      titleInput.value?.focus()
    })
  }

  function cancelCreating() {
    title.value = ''
    isCreating.value = false
    emit('close')
  }

  function saveTask() {
    const trimmedTitle = title.value.trim()

    if (!trimmedTitle) {
      return
    }

    emit('save', {
      title: trimmedTitle,
      description: '',
      taskDetails: {
        priority: 'low'
      }
    })

    title.value = ''
    isCreating.value = false
  }
</script>

<style scoped>
  .add-task {
    width: 100%;
    margin: 8px 0;
  }

  .add-task-trigger {
    display: flex;
    align-items: center;
    gap: 10px;
    width: 100%;
    padding: 12px 14px;
    border: 1px solid transparent;
    border-radius: 8px;
    background: transparent;
    color: #9aa4c2;
    text-align: left;
    font: inherit;
    cursor: pointer;
    transition: background 0.2s ease, color 0.2s ease;
  }

    .add-task-trigger:hover {
      background: #232b45;
      color: #eef1f8;
    }

  .plus {
    font-size: 20px;
    line-height: 1;
  }

  .add-task-editor {
    padding: 12px;
    background: #1a2136;
    border: 1px solid #8b7cf6;
    border-radius: 8px;
  }

    .add-task-editor input {
      box-sizing: border-box;
      width: 100%;
      padding: 10px 12px;
      border: 1px solid #2e3856;
      border-radius: 5px;
      outline: #232b45;
      color: #eef1f8;
      font: inherit;
    }

      .add-task-editor input:focus {
        border-color: #8b7cf6;
      }

  .actions {
    display: flex;
    justify-content: flex-end;
    gap: 10px;
    margin-top: 12px;
  }

    .actions button {
      padding: 8px 14px;
      border: none;
      border-radius: 5px;
      font: inherit;
      cursor: pointer;
    }

  .save-btn {
    background: #8b7cf6;
    color: white;
  }

    .save-btn:disabled {
      opacity: 0.5;
      cursor: not-allowed;
    }

  .cancel-btn {
    background: #232b45;
    color: #eef1f8;
  }

    .cancel-btn:hover {
      background: #2e3856;
    }
</style>

<template>
  <div v-if="modelValue"
       class="sprint-end-overlay"
       @click.self="closeDialog">
    <section class="sprint-end-dialog"
             role="dialog"
             aria-modal="true"
             aria-labelledby="end-sprint-title">
      <h2 id="end-sprint-title">End this sprint?</h2>

      <p>
        Completed tasks will remain on this sprint for reference.
        Unfinished tasks will be moved to the default board.
      </p>

      <div class="sprint-summary">
        <div>
          <span>Completed tasks</span>
          <strong>{{ completedTaskCount }}</strong>
        </div>

        <div>
          <span>Tasks returning to default board</span>
          <strong>{{ unfinishedTaskCount }}</strong>
        </div>
      </div>

      <p v-if="error" class="sprint-end-error">
        {{ error }}
      </p>

      <div class="sprint-end-actions">
        <button type="button"
                class="cancel-btn"
                :disabled="loading"
                @click="closeDialog">
          Cancel
        </button>

        <button type="button"
                class="confirm-end-btn"
                :disabled="loading"
                @click="$emit('confirm')">
          {{ loading ? 'Ending Sprint...' : 'Confirm End Sprint' }}
        </button>
      </div>
    </section>
  </div>
</template>

<script setup lang="ts">
  defineProps<{
    modelValue: boolean
    completedTaskCount: number
    unfinishedTaskCount: number
    loading: boolean
    error: string
  }>()

  const emit = defineEmits<{
    'update:modelValue': [value: boolean]
    confirm: []
  }>()

  function closeDialog() {
    emit('update:modelValue', false)
  }
</script>

<style scoped>
  .sprint-end-overlay {
    position: fixed;
    inset: 0;
    z-index: 1000;
    display: flex;
    align-items: center;
    justify-content: center;
    padding: 20px;
    background: rgba(0, 0, 0, 0.65);
  }

  .sprint-end-dialog {
    width: 100%;
    max-width: 480px;
    padding: 28px;
    border: 1px solid #2e3856;
    border-radius: 12px;
    background: #161c2c;
    color: #eef1f8;
    box-shadow: 0 16px 48px rgba(0, 0, 0, 0.4);
  }

    .sprint-end-dialog h2 {
      margin: 0 0 12px;
      font-size: 21px;
    }

    .sprint-end-dialog p {
      color: #aab3cc;
      line-height: 1.6;
    }

  .sprint-summary {
    display: grid;
    gap: 12px;
    margin: 22px 0;
  }

    .sprint-summary div {
      display: flex;
      justify-content: space-between;
      gap: 16px;
      padding: 12px;
      border-radius: 8px;
      background: #232b45;
    }

    .sprint-summary span {
      color: #aab3cc;
    }

    .sprint-summary strong {
      color: #fff;
    }

  .sprint-end-error {
    color: #ff9ca8 !important;
  }

  .sprint-end-actions {
    display: flex;
    justify-content: flex-end;
    flex-wrap: wrap;
    gap: 10px;
    margin-top: 24px;
  }

  .cancel-btn,
  .confirm-end-btn {
    padding: 10px 14px;
    border-radius: 7px;
    font-weight: 600;
    cursor: pointer;
  }

  .cancel-btn {
    border: 1px solid #3b4664;
    background: transparent;
    color: #eef1f8;
  }

  .confirm-end-btn {
    border: none;
    background: #963448;
    color: #fff;
  }

    .cancel-btn:disabled,
    .confirm-end-btn:disabled {
      opacity: 0.6;
      cursor: not-allowed;
    }
</style>

<template>
  <div class="modal-overlay" id="modalOverlay">
    <div class="modal">
      <h3 id="modalTitle">Add New Task</h3>
      <label for="taskTitle">Title</label>
      <input type="text" id="taskTitle" placeholder="Enter task title" maxlength="60" />

      <label for="taskDescription">Description</label>
      <textarea id="taskDescription" placeholder="Add more details..." rows="3"></textarea>

      <label for="taskPriority">Priority</label>
      <select id="taskPriority">
        <option value="low">Low</option>
        <option value="medium">Medium</option>
        <option value="high">High</option>
      </select>

      <div class="modal-actions">
        <button id="cancelTaskBtn" class="cancel-btn" @click="emit('close')">Cancel</button>
        <button id="saveTaskBtn" class="save-btn" @click="emit('save')">Save</button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
  const emit = defineEmits(['close', 'save'])
</script>

<style scoped>
  .modal-overlay {
    display: block;
    position: fixed;
    inset: 0;
    background: rgba(5, 8, 16, 0.7);
    backdrop-filter: blur(3px);
    align-items: center;
    justify-content: center;
    z-index: 100;
  }

  .modal-overlay.active {
    display: flex;
  }

  .modal {
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 8px;
    padding: 26px;
    width: 90%;
    max-width: 420px;
    box-shadow: 0 8px 24px rgba(0, 0, 0, 0.35);
    animation: pop 0.5s ease;
  }

  .modal h3 {
    margin-bottom: 16px;
    font-size: 18px;
  }

  .modal label {
    display: block;
    font-size: 12.5px;
    color: #9aa4c2;
    margin: 12px 0 6px;
  }

  .modal input,
  .modal textarea,
  .modal select {
    width: 100%;
    background: #232b45;
    border: 1px solid #2e3856;
    color: #eef1f8;
    padding: 10px 12px;
    border-radius: 5px;
    font-size: 13.5px;
    resize: none;
  }

  .modal input:focus,
  .modal textarea:focus,
  .modal select:focus {
    outline: 1px solid #8b7cf6;
  }

  .modal-actions {
    display: flex;
    justify-content: flex-end;
    gap: 10px;
    margin-top: 22px;
  }

  .task-title {
    font-size: 14.5px;
    font-weight: 600;
    margin-bottom: 6px;
    padding-right: 20px;
    word-break: break-word;
  }

  .task-description {
    font-size: 12.5px;
    color: #9aa4c2;
    margin-bottom: 10px;
    word-break: break-word;
  }

  .task-footer {
    display: flex;
    justify-content: space-between;
    align-items: center;
  }
</style>

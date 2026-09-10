<template>
  <header class="app-header">
    <div class="header-content">
      <h1>Zezima <span>Backlog</span></h1>
      <button id="addTaskBtn" class="add-task-btn">Add Task</button>
    </div>
  </header>

  <!-- Kanban board panels -->
  <main class="board" id="board">
    <section class="column" data-status="todo">
      <div class="column-header">
        <h2><span class="dot dot-todo"></span>To Do</h2>
        <span class="task-count" id="count-todo">0</span>
      </div>
      <div class="task-list" id="todo" data-status="todo"></div>
    </section>

    <section class="column" data-status="inprogress">
      <div class="column-header">
        <h2><span class="dot dot-inprogress"></span>In Progress</h2>
        <span class="task-count" id="count-inprogress">0</span>
      </div>
      <div class="task-list" id="inprogress" data-status="inprogress"></div>
    </section>

    <section class="column" data-status="review">
      <div class="column-header">
        <h2><span class="dot dot-review"></span>In Review</h2>
        <span class="task-count" id="count-review">0</span>
      </div>
      <div class="task-list" id="review" data-status="review"></div>
    </section>

    <section class="column" data-status="done">
      <div class="column-header">
        <h2><span class="dot dot-done"></span>Done</h2>
        <span class="task-count" id="count-done">0</span>
      </div>
      <div class="task-list" id="done" data-status="done"></div>
    </section>
  </main>

  <!-- Model for adding new tasks -->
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
        <button id="cancelTaskBtn" class="cancel-btn">Cancel</button>
        <button id="saveTaskBtn" class="save-btn">Save</button>
      </div>
    </div>
  </div>

  <!-- Delete confirmation toast -->
  <div class="toast" id="toast"></div>
</template>

<script>

</script>

<style>
  * {
    margin: 0;
    padding: 0;
    box-sizing: border-box;
    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
  }

  body {
    background: linear-gradient(160deg, #0f1420, #10162a 60%, #0c1120);
    color: #eef1f8;
    min-height: 100vh;
  }

  .app-header {
    background: #161c2c;
    border-bottom: 1px solid #2e3856;
    position: sticky;
    top: 0;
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
    display: grid;
    grid-template-columns: repeat(4, minmax(0, 1fr));
    gap: 22px;
    padding: 28px 32px;
    width: 100%;
    max-width: 1600px;
    margin: 0 auto;
  }

  @media (max-width: 1000px) {
    .board {
      grid-template-columns: repeat(2, minmax(0, 1fr));
    }
  }

  @media (max-width: 600px) {
    .board {
      grid-template-columns: 1fr;
      padding: 20px 16px;
    }

    .header-content {
      padding: 14px 16px;
    }

    .app-header {
      font-size: 18px;
    }

    .add-task-btn {
      padding: 8px 14px;
      font-size: 13px;
    }
  }

  .column {
    background: #1a2136;
    border-radius: 8px;
    border: 1px solid #2e3856;
    display: flex;
    flex-direction: column;
    min-height: 500px;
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
    width: 9px;
    height: 9px;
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
    color: #9aa4c2;
    font-size: 12px;
    font-weight: 600;
    padding: 2px 9px;
    border-radius: 20px;
  }

  .task-list {
    flex: 1;
    padding: 14px;
    display: flex;
    flex-direction: column;
    gap: 12px;
    min-height: 100px;
    transition: all 0.25s ease;
  }

  .task-list.drag-over {
    background: rgba(139, 124, 246, 0.08);
    border: 2px solid #8b7cf6;
    border-radius: 10px;
  }

  .task-card {
    background: #232b45;
    border: 1px solid #2e3856;
    border-left: 4px solid #8b7cf6;
    border-radius: 10px;
    padding: 14px;
    cursor: grab;
    transition: all 0.25s ease;
    position: relative;
  }

  .task-card:hover {
    background: #2a3352;
    transform: translateY(-2px);
    box-shadow: 0 8px 24px rgba(0, 0, 0, 0.35);
  }

  .task-card.dragging {
    opacity: 0.4;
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

  .priority-bagde {
    font-size: 10.5px;
    font-weight: 700;
    text-transform: uppercase;
    padding: 3px 9px;
    border-radius: 20px;
    letter-spacing: 0.4px;
  }

  .priority-bagde.low {
    background: rgba(77, 171, 247, 0.15);
    color: #4dabf7;
  }

  .priority-bagde.medium {
    background: rgba(255, 146, 43, 0.15);
    color: #ff922b;
  }

  .priority-bagde.high {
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
    font-size: 15px;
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

  .empty-state {
    text-align: center;
    color: #9aa4c2;
    font-size: 13px;
    padding: 30px 10px;
    border: 1px dashed #2e3856;
    border-radius: 10px;
  }

  .modal-overlay {
    display: none;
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

  @keyframes pop {
    from {
      transform: scale(0.95);
      opacity: 0;
    }

    to {
      transform: scale(1);
      opacity: 1;
    }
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

  .btn-primary,
  .btn-secondary {
    padding: 9px 18px;
    border-radius: 5px;
    font-size: 13.5px;
    font-weight: 600;
    border: none;
    cursor: pointer;
    transition: all 0.25s ease;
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
</style>

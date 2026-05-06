<template>
  <div class="skill-group">
    <div class="group-title">{{ category }}</div>
    <div v-for="skill in skills" :key="skill.name" class="skill-item">
      <span class="skill-name">{{ skill.name }}</span>
      <div class="bar-wrap">
        <div class="bar" :style="{ width: skill.level + '%' }"></div>
      </div>
    </div>
  </div>
</template>

<script setup>
defineProps({
  category: String,
  skills: { type: Array, required: true }
})
</script>

<style scoped>
.skill-group { background: var(--bg2); border: 1px solid var(--border); border-radius: 4px; padding: 16px 20px; transition: border-color .2s; }
.skill-group:hover { border-color: rgba(0,229,255,0.3); }
.group-title { font-family: var(--mono); font-size: 10px; color: var(--accent2); letter-spacing: 2px; text-transform: uppercase; margin-bottom: 12px; }
.skill-item  { display: flex; align-items: center; justify-content: space-between; margin-bottom: 8px; }
.skill-name  { font-size: 13px; }
.bar-wrap    { width: 72px; height: 3px; background: rgba(255,255,255,0.08); border-radius: 2px; overflow: hidden; }
.bar         { height: 100%; border-radius: 2px; background: linear-gradient(90deg, var(--accent2), var(--accent)); }
</style>
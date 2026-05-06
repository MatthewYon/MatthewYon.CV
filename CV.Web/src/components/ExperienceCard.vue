<template>
  <div class="exp-card">
    <div class="exp-year">
      <span class="y-range">{{ exp.startYear }}–{{ exp.endYear ?? 'Présent' }}</span>
    </div>
    <div class="exp-body">
      <div class="exp-company">{{ exp.company }} · {{ exp.location }}</div>
      <div class="exp-role">{{ exp.role }}</div>
      <p class="exp-desc">{{ exp.description }}</p>
      <ul v-if="exp.details?.length" class="exp-details">
        <li v-for="detail in exp.details" :key="detail.title">
          <strong>{{ detail.title }}</strong> — {{ detail.content }}
        </li>
      </ul>
    </div>
  </div>
</template>

<script setup>
defineProps({
  exp: { type: Object, required: true }
})
</script>

<style scoped>
.exp-card {
  display: grid;
  grid-template-columns: 110px 1fr;
  border: 1px solid var(--border);
  border-radius: 4px;
  background: var(--bg2);
  margin-bottom: 12px;
  overflow: hidden;
  transition: border-color .2s;
}
.exp-card:hover { border-color: rgba(0,229,255,0.4); }
.exp-year {
  background: var(--bg3);
  padding: 20px 14px;
  font-family: var(--mono);
  border-right: 1px solid var(--border);
  display: flex;
  align-items: center;
}
.y-range    { color: var(--accent); font-size: 12px; font-weight: 700; }
.exp-body   { padding: 20px 24px; }
.exp-company { font-family: var(--mono); font-size: 11px; color: var(--accent3); letter-spacing: 1px; margin-bottom: 4px; }
.exp-role   { font-size: 16px; font-weight: 600; margin-bottom: 8px; }
.exp-desc   { font-size: 13px; color: var(--text2); line-height: 1.6; margin-bottom: 10px; }
.exp-details { list-style: none; display: flex; flex-direction: column; gap: 4px; }
.exp-details li { font-size: 12px; color: var(--text2); line-height: 1.5; padding-left: 10px; border-left: 2px solid var(--accent2); }
.exp-details strong { color: var(--text); }
</style>
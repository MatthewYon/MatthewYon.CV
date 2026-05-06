<template>
  <div class="proj-card" :class="{ featured: project.isFeatured }">
    <div class="proj-header">
      <div class="proj-engine">{{ project.engine }}</div>
      <span v-if="project.isFeatured" class="featured-badge">★ Projet phare</span>
    </div>
    <div class="proj-title">{{ project.title }}</div>
    <div class="proj-desc">{{ project.description }}</div>
    <a v-if="project.url" :href="project.url" target="_blank" class="proj-link">Voir ↗</a>
  </div>
</template>

<script setup>
defineProps({ project: { type: Object, required: true } })
</script>

<style scoped>
.proj-card {
  background: var(--bg2);
  border: 1px solid var(--border);
  border-radius: 4px;
  padding: 20px;
  cursor: pointer;
  transition: all .2s;
  position: relative;
  overflow: hidden;
}
.proj-card::before {
  content: '';
  position: absolute;
  top: 0; left: 0; right: 0;
  height: 2px;
  background: linear-gradient(90deg, var(--accent2), var(--accent));
  transform: scaleX(0);
  transform-origin: left;
  transition: transform .3s;
}
.proj-card:hover::before { transform: scaleX(1); }
.proj-card:hover { border-color: rgba(0,229,255,0.3); transform: translateY(-2px); }

/* Style spécial pour le projet phare */
.proj-card.featured {
  border-color: rgba(0,229,255,0.4);
  background: linear-gradient(135deg, var(--bg2) 0%, rgba(124,58,237,0.15) 100%);
  grid-column: 1 / -1; /* prend toute la largeur de la grille */
}
.proj-card.featured::before { transform: scaleX(1); }

.proj-header { display: flex; align-items: center; justify-content: space-between; margin-bottom: 8px; }
.proj-engine { font-family: var(--mono); font-size: 10px; color: var(--accent3); letter-spacing: 2px; }
.featured-badge {
  font-family: var(--mono);
  font-size: 10px;
  color: var(--accent);
  border: 1px solid rgba(0,229,255,0.3);
  padding: 2px 8px;
  border-radius: 2px;
  background: rgba(0,229,255,0.05);
}
.proj-title { font-size: 14px; font-weight: 600; margin-bottom: 8px; line-height: 1.3; }
.proj-desc  { font-size: 12px; color: var(--text2); line-height: 1.5; }
.proj-link  { display: inline-block; margin-top: 10px; font-family: var(--mono); font-size: 11px; color: var(--accent); text-decoration: none; }
</style>
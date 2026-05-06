<template>
  <main class="container">

    <!-- HERO -->
    <section class="hero">
      <p class="hero-tag fade-up delay-1">// DÉVELOPPEUR C# · UNITY · GAME DEV</p>
      <h1 class="hero-name fade-up delay-2">MATTHEW<br><span class="accent">YON</span></h1>
      <p class="hero-role fade-up delay-3">
        Développeur C# .NET / Unity · <span class="accent3">3 ans d'expérience</span> · France
      </p>
      <div class="hero-ctas fade-up delay-4">
        <a href="https://github.com/MatthewYon" target="_blank" class="btn btn-primary">GitHub ↗</a>
        <a href="https://matthewyon.itch.io" target="_blank" class="btn btn-secondary">itch.io ↗</a>
        <a href="mailto:matthew.yon3@gmail.com" class="btn btn-ghost">Contact</a>
      </div>
    </section>

    <!-- EXPÉRIENCES -->
    <section class="section">
      <div class="section-header">
        <span class="section-num">01</span>
        <h2 class="section-title">Expériences</h2>
        <div class="section-line"></div>
      </div>
      <div v-if="loading" class="loading">Chargement...</div>
      <ExperienceCard
        v-else
        v-for="exp in experiences"
        :key="exp.id"
        :exp="exp"
      />
    </section>

    <!-- COMPÉTENCES -->
    <section class="section">
      <div class="section-header">
        <span class="section-num">02</span>
        <h2 class="section-title">Compétences</h2>
        <div class="section-line"></div>
      </div>
      <div class="skills-grid">
        <SkillGroup
          v-for="(group, cat) in skillsByCategory"
          :key="cat"
          :category="cat"
          :skills="group"
        />
      </div>
    </section>

    <!-- PROJETS -->
    <section class="section">
      <div class="section-header">
        <span class="section-num">03</span>
        <h2 class="section-title">Projets</h2>
        <div class="section-line"></div>
      </div>
      <div class="projects-grid">
        <ProjectCard
          v-for="project in projects"
          :key="project.id"
          :project="project"
        />
      </div>
    </section>

  </main>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { experienceApi, projectApi, skillApi } from '@/services/api.js'
import ExperienceCard from '@/components/ExperienceCard.vue'
import ProjectCard    from '@/components/ProjectCard.vue'
import SkillGroup     from '@/components/SkillGroup.vue'

const loading     = ref(true)
const experiences = ref([])
const projects    = ref([])
const skills      = ref([])

const skillsByCategory = computed(() => {
  return skills.value.reduce((groups, skill) => {
    if (!groups[skill.category]) groups[skill.category] = []
    groups[skill.category].push(skill)
    return groups
  }, {})
})

async function loadData() {
  loading.value = true
  try {
    const [exps, projs, skls] = await Promise.all([
      experienceApi.getAll(),
      projectApi.getAll(),
      skillApi.getAll()
    ])
    experiences.value = exps
    projects.value    = projs
    skills.value      = skls
  } catch (err) {
    console.error('Erreur chargement :', err)
  } finally {
    loading.value = false
  }
}

onMounted(loadData)
</script>

<style scoped>
.hero { padding: 80px 0 60px; }
.hero-tag  { font-family: var(--mono); font-size: 11px; color: var(--accent); letter-spacing: 3px; margin-bottom: 16px; }
.hero-name { font-size: clamp(48px, 8vw, 88px); font-weight: 800; line-height: .95; margin-bottom: 8px; }
.accent    { color: var(--accent); }
.accent3   { color: var(--accent3); }
.hero-role { font-family: var(--mono); font-size: 14px; color: var(--text2); margin-bottom: 32px; }
.hero-ctas { display: flex; gap: 12px; flex-wrap: wrap; margin-bottom: 32px; }
.btn { padding: 10px 22px; font-family: var(--mono); font-size: 12px; letter-spacing: 1px; border-radius: 3px; cursor: pointer; text-decoration: none; transition: all .2s; }
.btn-primary   { background: var(--accent); color: #000; font-weight: 700; border: none; }
.btn-primary:hover { background: #00c4db; }
.btn-secondary { background: transparent; color: var(--accent); border: 1px solid var(--accent); }
.btn-ghost     { background: transparent; color: var(--text2); border: 1px solid var(--border); }
.skills-grid   { display: grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap: 12px; }
.projects-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(240px, 1fr)); gap: 12px; }
.loading { font-family: var(--mono); font-size: 13px; color: var(--text2); padding: 20px 0; }
</style>
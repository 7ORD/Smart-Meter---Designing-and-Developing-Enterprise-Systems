<script setup lang="ts">
import { computed, onMounted, watch } from 'vue';
import { RouterView, useRoute } from 'vue-router';
import LayoutDashboard from './layouts/LayoutDashboard.vue';
import LayoutLogin from './layouts/LayoutLogin.vue';
import { useMqttStore } from './stores/mqtt.ts';
import { router } from './router/index.ts';

const mqttStore = useMqttStore();
const route = useRoute();
const layouts = {
  dashboard: LayoutDashboard,
  login: LayoutLogin,
};
const currentLayout = computed(() => layouts[route.meta.layout]);

watch(() => mqttStore.latestAlert, (alert, _, onCleanup) => {
  if (!alert) return;

  const timeout = setTimeout(() => { mqttStore.latestAlert = null; }, 10_000);
  onCleanup(() => clearTimeout(timeout));
});

onMounted(async () => {
  if (mqttStore.client.status.state === 'disconnected') {
    router.push("/login");
    return;
  }
});
</script>

<template>
  <div class=" h-screen overflow-hidden overscroll-none">
    <component :is="currentLayout">
      <template #content>
        <RouterView />
      </template>
    </component>
  </div>

  <Teleport to="body">
    <div v-if="mqttStore.latestAlert"
      class="fixed right-5 bottom-18 left-5 z-40 ml-auto flex max-w-sm items-start gap-4 rounded-xl border border-amber-300/50 bg-panel p-4 text-app-text shadow-xl shadow-black/30">
      <div role="alert" class="min-w-0 flex-1">
        <p class="text-sm font-semibold text-amber-200">Meter alert</p>
        <p class="mt-1 max-h-40 overflow-y-auto wrap-anywhere text-sm">{{ mqttStore.latestAlert.content }}</p>
      </div>
      <button type="button" aria-label="Dismiss alert"
        class="rounded px-2 text-xl leading-none text-muted hover:text-app-text focus-visible:outline-2 focus-visible:outline-violet-400"
        @click="mqttStore.latestAlert = null">×</button>
    </div>
  </Teleport>
</template>

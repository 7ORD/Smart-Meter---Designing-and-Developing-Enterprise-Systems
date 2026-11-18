<script setup lang="ts">
import { computed, onMounted } from 'vue';
import { RouterView, useRoute } from 'vue-router';
import LayoutDashboard from './layouts/LayoutDashboard.vue';
import LayoutLogin from './layouts/LayoutLogin.vue';
import { useMqttStore } from './stores/mqtt.ts';

const mqttStore = useMqttStore();
const route = useRoute();
const layouts = {
  dashboard: LayoutDashboard,
  login: LayoutLogin,
};
const currentLayout = computed(() => layouts[route.meta.layout]);

onMounted (async () => {
  mqttStore.clientId = "TestClient";
  await mqttStore.connect();
  await mqttStore.subscribeToTopics();

  await mqttStore.client.publish (`${mqttStore.clientId}/connection`, "connected", 0);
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
</template>

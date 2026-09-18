<script setup lang="ts">
import IconElectric from '../../assets/IconElectric.vue';
import Card from '../Card.vue';

</script>

<template>
    <Card title="Current Consumption" :icon="IconElectric" class=" col-start-1">
        <div class="flex flex-row gap-1">
            <IconElectric class=" size-14 text-header" />
            <span class=" text-6xl ml-auto text-black/60">
                2.10 kWh
            </span>
        </div>
    </Card>
</template>
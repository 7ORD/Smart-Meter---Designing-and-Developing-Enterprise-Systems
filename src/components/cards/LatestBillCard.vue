<script setup lang="ts">
import IconBills from '../../assets/IconBills.vue';
import Card from '../Card.vue';

</script>

<template>
    <Card title="Today's Expendature" :icon="IconBills" class=" col-start-1">
        <div class="flex flex-row gap-1">
            <IconBills class=" size-14 text-header" />
            <span class="ml-auto text-6xl text-black/60">
                £13.17
            </span>
        </div>
    </Card>
</template>
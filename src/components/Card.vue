<script setup lang="ts">
import { ref, type Component } from 'vue';
import IconChevronUp from '../assets/IconChevronUp.vue';
import IconChevronDown from '../assets/IconChevronDown.vue';

const p = defineProps<{
    title?: string;
    icon?: Component;
}>();

const expanded = ref<boolean>(true);

function beforeEnter(el: Element) {
    const element = el as HTMLElement;
    element.style.height = '0';
}

function enter(el: Element) {
    const element = el as HTMLElement;

    void element.offsetHeight;
    element.style.height = `${element.scrollHeight}px`;
}

function afterEnter(el: Element) {
    const element = el as HTMLElement;
    element.style.height = 'auto';
}

function beforeLeave(el: Element) {
    const element = el as HTMLElement;
    element.style.height = `${element.scrollHeight}px`;
}

function leave(el: Element) {
    const element = el as HTMLElement;

    void element.offsetHeight;
    element.style.height = '0';
}


</script>

<template>
    <div class="flex flex-col w-full">
        <div v-if="p.title"
            class="flex flex-row gap-3 bg-header font-semibold text-lg text-white p-3 cursor-pointer duration-100"
            :class="expanded ? 'rounded-t-lg' : 'rounded-lg'" @click="expanded = !expanded">
            <component v-if="p.icon" :is="p.icon" class="my-auto" />
            {{ title }}
            <component :is="expanded ? IconChevronUp : IconChevronDown" class="my-auto ml-auto" />
        </div>

        <div class="overflow-hidden">
            <Transition enter-active-class="transition-[height] duration-300 ease-out"
                leave-active-class="transition-[height] duration-300 ease-in" @before-enter="beforeEnter" @enter="enter"
                @after-enter="afterEnter" @before-leave="beforeLeave" @leave="leave">
                <div v-if="expanded" class="flex flex-col border-header p-3" :class="p.title
                    ? 'border-x-2 border-b-2 rounded-b-lg'
                    : 'border-2 rounded-lg'">
                    <slot />
                </div>
            </Transition>
        </div>
    </div>
</template>
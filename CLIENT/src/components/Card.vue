<script setup lang="ts">
import { ref, type Component } from 'vue';
import IconChevronUp from '../assets/IconChevronUp.vue';
import IconChevronDown from '../assets/IconChevronDown.vue';

const p = defineProps<{
    title?: string;
    sideTitle?: string;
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
    <div class="flex w-full" :class="p.title ? 'flex-col w-full' : p.sideTitle ? 'flex-row' : 'flex-col'">
        <div v-if="p.title || p.sideTitle"
            class="flex flex-row gap-3 bg-header font-semibold text-lg text-white p-3  duration-100"
            :class="title ? expanded ? 'rounded-t-lg cursor-pointer' : 'rounded-lg cursor-pointer' : sideTitle ? 'rounded-l-lg' : 'rounded-lg'"
            @click="title ? expanded = !expanded : ''">


            <component v-if="p.icon" :is="p.icon" class="my-auto" />
            {{ title ? p.title : sideTitle ? p.sideTitle : '' }}
            <component v-if="title" :is="expanded ? IconChevronUp : IconChevronDown" class="my-auto ml-auto" />
        </div>

        <div class="overflow-hidden flex-1">
            <Transition enter-active-class="transition-[height] duration-300 ease-out"
                leave-active-class="transition-[height] duration-300 ease-in" @before-enter="beforeEnter" @enter="enter"
                @after-enter="afterEnter" @before-leave="beforeLeave" @leave="leave">
                <div v-if="expanded" class="flex flex-col w-full border-header p-3" :class="p.title
                    ? 'border-x-2 border-b-2 rounded-b-lg'
                    : p.sideTitle ? 'border-y-2 border-r-2 rounded-r-lg' : 'border-2 rounded-lg'">
                    <slot />
                </div>
            </Transition>
        </div>
    </div>
</template>
import { createRouter, createWebHistory } from "vue-router";
import MeteoriteList from "../views/MeteoriteList.vue";
import GroupedByYear from "../views/GroupedByYear.vue";

const routes = [
  {
    path: "/",
    name: "MeteoriteList",
    component: MeteoriteList,
  },
  {
    path: "/grouped",
    name: "GroupedByYear",
    component: GroupedByYear,
  },
];

const router = createRouter({
  history: createWebHistory(),
  routes,
});

export default router;

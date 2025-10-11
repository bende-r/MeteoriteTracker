<!-- src/views/MeteoriteList.vue -->
<template>
  <div>
    <div class="filters-panel">
      <div class="filter-group">
        <label for="yearFrom">Год (с):</label>
        <select id="yearFrom" v-model.number="filters.yearFrom">
          <option :value="null">Любой</option>
          <option v-for="year in yearOptions" :key="year" :value="year">
            {{ year }}
          </option>
        </select>
      </div>
      <div class="filter-group">
        <label for="yearTo">Год (по):</label>
        <select id="yearTo" v-model.number="filters.yearTo">
          <option :value="null">Любой</option>
          <option v-for="year in yearOptions" :key="year" :value="year">
            {{ year }}
          </option>
        </select>
      </div>
      <div class="filter-group">
        <label for="recClass">Класс:</label>
        <select id="recClass" v-model="filters.recClass">
          <option value="">Все</option>
          <option
            v-for="recClass in metadata.recClasses"
            :key="recClass"
            :value="recClass"
          >
            {{ recClass }}
          </option>
        </select>
      </div>
      <div class="filter-group">
        <label for="nameContains">Название:</label>
        <input
          type="text"
          id="nameContains"
          v-model.trim="filters.nameContains"
          @keyup.enter="applyFilters"
          placeholder="Например, 'Aachen'"
        />
      </div>

      <div class="button-group">
        <button @click="applyFilters" class="apply-btn">Применить</button>
        <button @click="resetFilters" class="reset-btn">Сбросить</button>
      </div>
    </div>

    <div v-if="loading" class="status-message">Загрузка данных...</div>
    <div v-if="error" class="status-message error">{{ error }}</div>

    <div v-if="!loading && !error" class="table-container">
      <table>
        <thead>
          <tr>
            <th @click="handleSort('name')" class="sortable">
              Название
              <span v-if="sorting.sortBy === 'name'">{{
                sorting.sortDescending ? "▼" : "▲"
              }}</span>
            </th>
            <th>Тип названия</th>
            <th @click="handleSort('recClass')" class="sortable">
              Класс
              <span v-if="sorting.sortBy === 'recClass'">{{
                sorting.sortDescending ? "▼" : "▲"
              }}</span>
            </th>
            <th @click="handleSort('mass')" class="sortable">
              Масса (г)
              <span v-if="sorting.sortBy === 'mass'">{{
                sorting.sortDescending ? "▼" : "▲"
              }}</span>
            </th>
            <th>Статус падения</th>
            <th @click="handleSort('year')" class="sortable">
              Год
              <span v-if="sorting.sortBy === 'year'">{{
                sorting.sortDescending ? "▼" : "▲"
              }}</span>
            </th>
            <th>Широта</th>
            <th>Долгота</th>
          </tr>
        </thead>
        <tbody>
          <tr v-if="data.length === 0">
            <td colspan="8">Данные не найдены.</td>
          </tr>
          <tr v-for="meteorite in data" :key="meteorite.id">
            <td>{{ meteorite.name }}</td>
            <td>{{ meteorite.nameType }}</td>
            <td>{{ meteorite.recClass }}</td>
            <td>{{ meteorite.mass?.toFixed(2) ?? "N/A" }}</td>
            <td>{{ meteorite.fall }}</td>
            <td>{{ meteorite.year ?? "N/A" }}</td>
            <td>{{ meteorite.latitude?.toFixed(6) ?? "N/A" }}</td>
            <td>{{ meteorite.longitude?.toFixed(6) ?? "N/A" }}</td>
          </tr>
        </tbody>
      </table>
      <Pagination
        :current-page="pagination.pageNumber"
        :total-pages="totalPages"
        @page-change="handlePageChange"
      />
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, computed, watch } from "vue";
import { getFilterMetadata, getMeteorites } from "../services/apiService.js";
import Pagination from "../components/Pagination.vue";

const data = ref([]);
const metadata = ref({ minYear: 0, maxYear: 0, recClasses: [] });
const loading = ref(true);
const error = ref(null);

const filters = reactive({
  yearFrom: null,
  yearTo: null,
  recClass: "",
  nameContains: "",
});
const sorting = reactive({ sortBy: "name", sortDescending: false });
const pagination = reactive({ pageNumber: 1, pageSize: 15, totalCount: 0 });

const initialFilters = {
  yearFrom: null,
  yearTo: null,
  recClass: "",
  nameContains: "",
};

const totalPages = computed(() =>
  Math.ceil(pagination.totalCount / pagination.pageSize)
);
const yearOptions = computed(() => {
  if (!metadata.value.minYear || !metadata.value.maxYear) return [];
  const years = [];
  for (let y = metadata.value.maxYear; y >= metadata.value.minYear; y--)
    years.push(y);
  return years;
});

async function fetchMetadata() {
  try {
    const response = await getFilterMetadata();
    metadata.value = response.data;
  } catch (err) {
    error.value = "Не удалось загрузить данные для фильтров.";
    console.error("Ошибка при загрузке метаданных:", err);
  }
}

async function fetchData() {
  loading.value = true;
  error.value = null;
  try {
    const params = {
      yearFrom: filters.yearFrom,
      yearTo: filters.yearTo,
      recClass: filters.recClass,
      nameContains: filters.nameContains,
      sortBy: sorting.sortBy,
      sortDescending: sorting.sortDescending,
      pageNumber: pagination.pageNumber,
      pageSize: pagination.pageSize,
    };
    const response = await getMeteorites(params);
    data.value = response.data.items;
    pagination.totalCount = response.data.totalCount;
    pagination.pageNumber = response.data.pageNumber;
  } catch (err) {
    error.value = "Ошибка при загрузке данных.";
    console.error(err);
  } finally {
    loading.value = false;
  }
}

function applyFilters() {
  pagination.pageNumber = 1;
  fetchData();
}

function resetFilters() {
  Object.assign(filters, initialFilters);
  applyFilters();
}

function handleSort(column) {
  if (sorting.sortBy === column) {
    sorting.sortDescending = !sorting.sortDescending;
  } else {
    sorting.sortBy = column;
    sorting.sortDescending = false;
  }
  applyFilters();
}

function handlePageChange(newPage) {
  if (pagination.pageNumber !== newPage) {
    pagination.pageNumber = newPage;
    fetchData();
  }
}

onMounted(async () => {
  await fetchMetadata();
  await fetchData();
});

watch([() => filters.yearFrom, () => filters.yearTo], ([newFrom, newTo]) => {
  if (newFrom && newTo && newFrom > newTo) filters.yearTo = newFrom;
});
</script>

<style scoped>
.filters-panel {
  display: flex;
  flex-wrap: wrap;
  gap: 1.5rem;
  padding: 1.5rem;
  background-color: #fff;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  margin-bottom: 2rem;
  align-items: flex-end;
}
.filter-group {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}
.filter-group label {
  font-weight: 500;
  font-size: 0.9rem;
}
.filter-group select,
.filter-group input {
  padding: 0.6rem;
  border: 1px solid #ccc;
  border-radius: 4px;
  min-width: 150px;
}

.button-group {
  display: flex;
  gap: 0.5rem;
}
.apply-btn,
.reset-btn {
  padding: 0.6rem 1.5rem;
  border: none;
  border-radius: 4px;
  font-weight: bold;
  cursor: pointer;
  transition: background-color 0.2s, color 0.2s;
  height: fit-content;
}
.apply-btn {
  background-color: #42b983;
  color: white;
}
.apply-btn:hover {
  background-color: #36a374;
}
.reset-btn {
  background-color: #f0f0f0;
  color: #333;
  border: 1px solid #ccc;
}
.reset-btn:hover {
  background-color: #e0e0e0;
}

.status-message {
  text-align: center;
  padding: 2rem;
  font-size: 1.2rem;
  color: #666;
}
.status-message.error {
  color: #d9534f;
}
.table-container {
  background-color: #fff;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  overflow-x: auto;
}
table {
  width: 100%;
  border-collapse: collapse;
}
th,
td {
  padding: 1rem;
  text-align: left;
  border-bottom: 1px solid #eee;
  white-space: nowrap;
}
th.sortable {
  cursor: pointer;
  user-select: none;
}
th.sortable:hover {
  background-color: #f0f0f0;
}
</style>

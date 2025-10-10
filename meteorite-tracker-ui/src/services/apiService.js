import axios from "axios";

const apiClient = axios.create({
  baseURL: "https://localhost:7049/api",
  headers: {
    "Content-Type": "application/json",
  },
});

export const getFilterMetadata = () => {
  return apiClient.get("/meteorites/filter-metadata");
};

export const getGroupedByYear = (params) => {
  return apiClient.get("/meteorites/grouped/year", { params });
};

export const getMeteorites = (params) => {
  return apiClient.get("/meteorites", { params });
};

<template>
  <div id="app-container">
    <header>
      <h1>Meteorite Tracker</h1>
      <nav>
        <router-link to="/">Общий список</router-link>
        <router-link to="/grouped">Группировка по годам</router-link>
      </nav>
    </header>

    <main>
      <router-view />
    </main>
  </div>
</template>

<style>
body {
  font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, Helvetica,
    Arial, sans-serif;
  margin: 0;
  background-color: #f4f7f6;
  color: #333;
}
#app-container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 1rem;
}
header {
  text-align: center;
  margin-bottom: 2rem;
  color: #2c3e50;
}

nav {
  display: flex;
  justify-content: center;
  border-bottom: 2px solid #ddd;
  margin-bottom: 2rem;
}
nav a {
  padding: 1rem 1.5rem;
  text-decoration: none;
  color: #666;
  font-weight: 500;
  border-bottom: 3px solid transparent;
  transform: translateY(2px);
}
nav a:hover {
  color: #333;
}

nav a.router-link-exact-active {
  color: #42b983;
  border-bottom-color: #42b983;
}
</style>

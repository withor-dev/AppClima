const API_BASE = "http://localhost:5039/api/clima";

let graficoEvolucao = null;
let graficoComparacao = null;

async function carregarDashboard() {
  const cidade = document.getElementById("cidades").value;

  await carregarResumo(cidade);
  await carregarHistorico(cidade);
}

async function carregarResumo(cidade) {
  try {
    const response = await fetch(`${API_BASE}/resumo/${cidade}`);
    if (response.ok) {
      const data = await response.json();
      document.getElementById("temperatura").textContent =
        `${data.temperatura}°C`;
      document.getElementById("temperaturaMinima").textContent =
        `${data.temperaturaMinima}°C`;
      document.getElementById("temperaturaMaxima").textContent =
        `${data.temperaturaMaxima}°C`;
    } else {
      console.warn("Sem dados de sumário para hoje.");
      limparResumo();
    }
  } catch (error) {
    console.error("Erro ao buscar sumário:", error);
  }
}

function limparResumo() {
  document.getElementById("temperatura").textContent = "Sem Dados";
  document.getElementById("temperaturaMinima").textContent = "Sem Dados";
  document.getElementById("temperaturaMaxima").textContent = "Sem Dados";
}

async function carregarHistorico(cidade) {
  try {
    const response = await fetch(`${API_BASE}/historico/${cidade}`);
    if (response.ok) {
      const data = await response.json();
      gerarGraficoEvolucao(data);
      gerarGraficoComparacao(data);
    }
  } catch (error) {
    console.error("Erro ao buscar histórico:", error);
  }
}

function gerarGraficoEvolucao(data) {
  if (graficoEvolucao) graficoEvolucao.destroy();

  const temperaturas = data.map((d) => d.temperatura);
  const labels = data.map((d) => new Date(d.data).toLocaleTimeString());
  const contexto = document.getElementById("graficoEvolucao").getContext("2d");

  graficoEvolucao = new Chart(contexto, {
    type: "line",
    data: {
      labels: labels,
      datasets: [
        {
          label: "Temperatura Atual (°C)",
          data: temperaturas,
          borderColor: "#3498db",
          tension: 0.4,
          fill: false,
        },
      ],
    },
    options: {
      responsive: true,
      plugins: { title: { display: true, text: "Evolução Recente" } },
    },
  });
}

function gerarGraficoComparacao(data) {
  if (graficoComparacao) graficoComparacao.destroy();

  const teperaturasMinimas = data.map((d) => d.temperaturaMinima);
  const teperaturasMaximas = data.map((d) => d.temperaturaMaxima);
  const labels = data.map((d) => new Date(d.data).toLocaleTimeString());
  const contexto = document
    .getElementById("graficoComparacao")
    .getContext("2d");

  graficoComparacao = new Chart(contexto, {
    type: "bar",
    data: {
      labels: labels,
      datasets: [
        {
          label: "Mínima",
          data: teperaturasMinimas,
          backgroundColor: "#e74c3c",
        },
        {
          label: "Máxima",
          data: teperaturasMaximas,
          backgroundColor: "#2ecc71",
        },
      ],
    },
    options: {
      responsive: true,
      plugins: { title: { display: true, text: "Variação Min/Max" } },
    },
  });
}

document.addEventListener("DOMContentLoaded", carregarDashboard);

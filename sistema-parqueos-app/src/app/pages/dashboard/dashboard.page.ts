import { Component, OnInit, ElementRef, ViewChild } from '@angular/core';
import { DashboardService } from '../../services/dashboard.service';
import { DashboardResumen } from '../../models/dashboard.model';
import Chart from 'chart.js/auto';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.page.html',
  styleUrls: ['./dashboard.page.scss'],
  standalone: false
})
export class DashboardPage implements OnInit {
  @ViewChild('occupancyChart') occupancyChartRef!: ElementRef;
  resumen?: DashboardResumen;
  cargando = true;
  chart?: Chart;

  constructor(private dashboardService: DashboardService) {}

  ngOnInit() {
    this.cargarDatos();
  }

  ionViewWillEnter() {
    this.cargarDatos();
  }

  cargarDatos(event?: any) {
    this.cargando = true;
    this.dashboardService.obtenerResumen().subscribe({
      next: (res) => {
        this.cargando = false;
        if (event) event.target.complete();
        if (res && res.exito) {
          this.resumen = res.datos;
          setTimeout(() => this.renderGrafico(), 200);
        }
      },
      error: () => {
        this.cargando = false;
        if (event) event.target.complete();
      }
    });
  }

  renderGrafico() {
    if (!this.resumen || !this.occupancyChartRef) return;

    if (this.chart) {
      this.chart.destroy();
    }

    const ocupados = this.resumen.totalEspacios - this.resumen.espaciosDisponibles;
    const disponibles = this.resumen.espaciosDisponibles;

    this.chart = new Chart(this.occupancyChartRef.nativeElement, {
      type: 'doughnut',
      data: {
        labels: ['Espacios Ocupados', 'Espacios Disponibles'],
        datasets: [{
          data: [ocupados, disponibles],
          backgroundColor: ['#ef4444', '#10b981'],
          borderWidth: 2,
          borderColor: '#ffffff'
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: {
            position: 'bottom',
            labels: {
              font: { family: "'Inter', sans-serif", size: 13 }
            }
          }
        }
      }
    });
  }
}

import { Component, ElementRef, OnDestroy, afterRenderEffect, input, viewChild } from '@angular/core';
import { Chart, ChartConfiguration, registerables } from 'chart.js';

Chart.register(...registerables);

// Tanak omotac oko Chart.js: crta grafikon iz zadate konfiguracije i crta ga ponovo kad se ona promeni
@Component({
  selector: 'app-grafikon',
  templateUrl: './grafikon.html',
  styleUrl: './grafikon.scss',
})
export class Grafikon implements OnDestroy {
  readonly konfiguracija = input.required<ChartConfiguration>();

  private readonly platno = viewChild.required<ElementRef<HTMLCanvasElement>>('platno');
  private grafikon?: Chart;

  constructor() {
    afterRenderEffect(() => {
      const k = this.konfiguracija();
      this.grafikon?.destroy();
      this.grafikon = new Chart(this.platno().nativeElement, {
        ...k,
        options: { responsive: true, maintainAspectRatio: false, ...k.options },
      });
    });
  }

  ngOnDestroy(): void {
    this.grafikon?.destroy();
  }
}
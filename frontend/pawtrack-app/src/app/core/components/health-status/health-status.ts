import { Component, OnInit, inject, signal } from '@angular/core';
import { Health, HealthResponse } from '../../services/health';

@Component({
  selector: 'app-health-status',
  templateUrl: './health-status.html',
})
export class HealthStatus implements OnInit {
  private readonly health = inject(Health);

  protected readonly loading = signal(true);
  protected readonly response = signal<HealthResponse | null>(null);
  protected readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.health.getHealth().subscribe({
      next: (response) => {
        this.response.set(response);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Geen verbinding met de back-end.');
        this.loading.set(false);
      },
    });
  }
}

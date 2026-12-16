import { Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { ChangeDetectorRef } from '@angular/core';
import { Cat } from '../../models/cat';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';
import { DecimalPipe } from '@angular/common';

@Component({
  selector: 'app-cat-list',
  standalone: true,
  imports: [RouterLink, DatePipe, DecimalPipe],
  templateUrl: './cat-list.html',
})
export class CatList implements OnInit {
  private http = inject(HttpClient);
  private cdr = inject(ChangeDetectorRef);

  cats: Cat[] = [];
  overweightCats: Cat[] = [];
  underweightCats: Cat[] = [];

  ngOnInit(): void {
    this.getCats();
  }

  getCatEmoji(catHealth: string): string {
    switch (catHealth) {
      case 'healthy':
        return '😺';
      case 'underweight':
      case 'overweight':
        return '😾';
      default:
        return '🐱';
    }
  }
  getTotalWeight(): number {
    return this.cats.reduce((total, cat) => total + Number(cat.weightInKg), 0);
  }
  getWeightStatus(weight: number): string {
    if (weight < 3) return 'underweight';
    if (weight > 6) return 'overweight';
    return 'healthy';
  }

  showOnlyOverweightCats(): void {
    this.cats = this.overweightCats;
  }

  showOnlyUnderweightCats(): void {
    this.cats = this.underweightCats;
  }

  getCats(): void {
    this.http.get<Cat[]>(`${environment.apiUrl}/cat`).subscribe({
      next: (response) => {
        this.cats = response.map((cat) => ({
          ...cat,
          emoji: this.getCatEmoji(this.getWeightStatus(cat.weightInKg)),
        }));
        this.overweightCats = this.cats.filter(
          (cat) => this.getWeightStatus(cat.weightInKg) === 'overweight',
        );
        this.underweightCats = this.cats.filter(
          (cat) => this.getWeightStatus(cat.weightInKg) === 'underweight',
        );
        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error('Error fetching cats:', error);
      },
    });
  }

  deleteCat(id: number): void {
    const confirmed = confirm('Are you sure you want to delete this cat?');

    if (!confirmed) {
      return;
    }

    this.http.delete<void>(`${environment.apiUrl}/cat/${id}`).subscribe({
      next: () => {
        this.cats = this.cats.filter((cat) => cat.id !== id);

        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error('DELETE failed:', error);
        alert('Failed to delete cat. Please try again.');
      },
    });
  }
}

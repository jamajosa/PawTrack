import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Cat } from '../../models/cat';
import { environment } from '../../../environments/environment';

@Component({
  imports: [ReactiveFormsModule, RouterLink],
  selector: 'app-cat-edit',
  styleUrl: './cat-edit.scss',
  templateUrl: './cat-edit.html',
})
export class CatEdit implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly formBuilder = inject(FormBuilder);

  readonly catForm = this.formBuilder.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    weightInKg: [0, [Validators.required, Validators.min(0.01)]],
    birthDate: [''],
  });

  catId = 0;
  readonly isLoading = signal(true);
  readonly isSaving = signal(false);
  readonly errorMessage = signal('');

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(id) || id <= 0) {
      this.errorMessage.set('The requested cat could not be found.');
      this.isLoading.set(false);
      return;
    }

    this.catId = id;
    this.http.get<Cat>(`${environment.apiUrl}/cat/${id}`).subscribe({
      next: (cat) => {
        this.catForm.patchValue({
          name: cat.name,
          weightInKg: Number(cat.weightInKg),
          birthDate: cat.birthDate ? this.toDateInputValue(cat.birthDate) : '',
        });
        this.isLoading.set(false);
      },
      error: (error) => {
        console.error('Error fetching cat:', error);
        this.errorMessage.set('Unable to load this cat. Please try again.');
        this.isLoading.set(false);
      },
    });
  }

  save(): void {
    if (this.catForm.invalid || this.isSaving()) {
      this.catForm.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set('');
    const formValue = this.catForm.getRawValue();

    this.http.patch<void>(`${environment.apiUrl}/cat/${this.catId}`, {
      name: formValue.name.trim(),
      weightInKg: formValue.weightInKg,
      birthDate: formValue.birthDate || null,
    }).subscribe({
      next: () => this.router.navigate(['/']),
      error: (error) => {
        console.error('Error updating cat:', error);
        this.errorMessage.set('Unable to save changes. Please try again.');
        this.isSaving.set(false);
      },
    });
  }

  private toDateInputValue(value: Date | string): string {
    const date = String(value);
    return date.length >= 10 ? date.slice(0, 10) : '';
  }
}

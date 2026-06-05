import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { GameService } from '../../services/GameService';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { GameEntity } from '../../models/GameEntity';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-edit',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './edit.component.html',
  styleUrl: './edit.component.scss'
})
export class EditComponent {
  private readonly api = inject(GameService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly formBuilder = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly isSaving = signal(false);
  protected readonly isLoading = signal(false);
  protected readonly gameId = signal<number | null>(null);
  protected readonly pageTitle = computed(() => (this.gameId() ? 'Edit game' : 'Create game'));
  protected readonly pageSubtitle = computed(() => this.gameId() ? 'Update an existing game.' : 'Add a new game.');

  protected readonly form = this.formBuilder.nonNullable.group({
    title: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(120)]],
    studio: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(120)]],
    genre: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(60)]],
    platform: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(60)]],
    releaseDate: ['', Validators.required],
    price: [9.99, [Validators.required, Validators.min(0)]],
    isMultiplayer: [false, Validators.required],
    description: ['', [Validators.required, Validators.minLength(20), Validators.maxLength(2000)]]
  });

  constructor() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (Number.isInteger(id) && id > 0) {
      this.gameId.set(id);
      this.loadGame(id);
      return;
    }
  }

  protected save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);

    const request = this.toRequest();
    const gameId = this.gameId();
    const request$ = gameId ? this.api.update(gameId, request) : this.api.create(request);

    request$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (game) => {
        this.isSaving.set(false);
        void this.router.navigate(['/'], { queryParams: { saved: game.title } });
      },
      error: () => {
        this.isSaving.set(false);
      }
    });
  }

  protected fieldError(fieldName: keyof typeof this.form.controls): string {
    const control = this.form.controls[fieldName];
    if (!control.touched || !control.errors) {
      return '';
    }

    if (control.errors['required']) {
      return 'This field is required.';
    }

    if (control.errors['minlength']) {
      return `Please enter at least ${control.errors['minlength'].requiredLength} characters.`;
    }

    if (control.errors['maxlength']) {
      return `Please keep this under ${control.errors['maxlength'].requiredLength} characters.`;
    }

    if (control.errors['min']) {
      return `The value must be at least ${control.errors['min'].min}.`;
    }

    if (control.errors['max']) {
      return `The value cannot exceed ${control.errors['max'].max}.`;
    }

    return 'Please review this field.';
  }

  private loadGame(id: number): void {
    this.isLoading.set(true);
    this.api
      .getById(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (game) => {
          this.patchForm(game);
          this.isLoading.set(false);
        },
        error: () => {
          this.isLoading.set(false);
        }
      });
  }

  private patchForm(game: GameEntity): void {
    this.form.setValue({
      title: game.title,
      studio: game.studio,
      genre: game.genre,
      platform: game.platform,
      releaseDate: game.releaseDate,
      price: game.price,
      isMultiplayer: game.isMultiplayer,
      description: game.description
    });
  }

  private toRequest(): GameEntity {
    const value = this.form.getRawValue();
    return {
      id: 0,
      title: value.title,
      studio: value.studio,
      genre: value.genre,
      platform: value.platform,
      releaseDate: value.releaseDate,
      price: Number(value.price),
      isMultiplayer: value.isMultiplayer,
      description: value.description
    };
  }
}

import { Component, computed, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { GameBrowserList, GameSort } from '../../models/GameEntity';
import { GameService } from '../../services/GameService';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-browsing',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './browsing.component.html',
  styleUrl: './browsing.component.scss'
})
export class BrowsingComponent {
  private readonly api = inject(GameService);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly gameBrowserList = signal<GameBrowserList | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly search = signal('');
  protected readonly sortBy = signal<GameSort>('title');

  protected readonly games = computed(() => this.gameBrowserList()?.games ?? []);
  protected readonly totalCount = computed(() => this.gameBrowserList()?.totalCount ?? 0);
  protected readonly filteredCount = computed(() => this.gameBrowserList()?.filteredCount ?? 0);
  protected readonly averageScore = computed(() => {
    const entries = this.games();
    if (!entries.length) {
      return 0;
    }

    const total = entries.reduce((sum) => sum, 0);
    return Math.round(total / entries.length);
  });
  protected readonly multiplayerCount = computed(() => this.games().filter((game) => game.isMultiplayer).length);

  constructor() {
    this.route.queryParamMap.pipe(takeUntilDestroyed()).subscribe();

    this.loadGames();
  }

  protected applyFilters(): void {
    this.loadGames();
  }

  protected clearFilters(): void {
    this.search.set('');
    this.sortBy.set('title');
    this.loadGames();
  }

  protected delete(gameId: number): void {
    if(gameId)
    {
      const request$ = this.api.delete(gameId);

      request$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: () => {
          this.applyFilters();
        }
      });
    }
  }

  private loadGames(): void {
    this.isLoading.set(true);

    this.api
      .browse({
        search: this.search(),
        sortBy: this.sortBy()
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (games) => {
          this.gameBrowserList.set(games);
          this.isLoading.set(false);
        },
        error: () => {
          this.isLoading.set(false);
        }
      });
  }
}

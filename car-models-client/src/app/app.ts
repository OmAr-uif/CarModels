import { Component, OnInit, OnDestroy, HostListener, ElementRef, ViewChild, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subject, Subscription } from 'rxjs';
import { debounceTime } from 'rxjs/operators';
import { CarService } from './services/car.service';
import { Make } from './models/make';
import { VehicleType } from './models/vehicle-type';
import { CarModel } from './models/car-model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class App implements OnInit, OnDestroy {
  makes: Make[] = [];
  filteredMakes: Make[] = [];
  vehicleTypes: VehicleType[] = [];
  models: CarModel[] = [];
  years: number[] = [];

  selectedMakeId: number | null = null;
  selectedMakeName: string = '';
  makeSearchText: string = '';
  showMakeDropdown: boolean = false;

  selectedYear: number | null = null;
  selectedVehicleType: string = '';

  loading = false;
  makesLoading = false;
  errorMessage = '';

  private readonly MAX_DISPLAY = 50;
  private searchSubject = new Subject<string>();
  private searchSub!: Subscription;

  @ViewChild('makeInput') makeInput!: ElementRef;

  constructor(private carService: CarService, private elementRef: ElementRef, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    const currentYear = new Date().getFullYear();
    for (let y = currentYear + 1; y >= 1990; y--) {
      this.years.push(y);
    }
    this.searchSub = this.searchSubject.pipe(debounceTime(200)).subscribe(query => {
      this.filterMakes(query);
      this.cdr.markForCheck();
    });
    this.loadMakes();
  }

  ngOnDestroy(): void {
    this.searchSub?.unsubscribe();
  }

  loadMakes(): void {
    this.makesLoading = true;
    this.carService.getAllMakes().subscribe({
      next: (data) => {
        this.makes = data;
        this.makesLoading = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.errorMessage = 'Failed to load makes.';
        this.makesLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  onMakeSearchInput(): void {
    this.showMakeDropdown = true;
    this.selectedMakeId = null;
    this.selectedMakeName = '';
    this.searchSubject.next(this.makeSearchText);
  }

  private filterMakes(text: string): void {
    const query = text.toLowerCase().trim();
    if (query.length === 0) {
      this.filteredMakes = this.makes.slice(0, this.MAX_DISPLAY);
    } else {
      this.filteredMakes = this.makes
        .filter(m => m.makeName.toLowerCase().includes(query))
        .slice(0, this.MAX_DISPLAY);
    }
  }

  onMakeFocus(): void {
    this.showMakeDropdown = true;
    if (!this.makeSearchText) {
      this.filteredMakes = this.makes.slice(0, this.MAX_DISPLAY);
    }
  }

  selectMake(make: Make): void {
    this.selectedMakeId = make.makeId;
    this.selectedMakeName = make.makeName;
    this.makeSearchText = make.makeName;
    this.showMakeDropdown = false;
    this.onMakeChange();
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: Event): void {
    if (!this.elementRef.nativeElement.querySelector('.make-autocomplete')?.contains(event.target)) {
      this.showMakeDropdown = false;
      if (this.makeSearchText && !this.selectedMakeId) {
        this.makeSearchText = this.selectedMakeName || '';
      }
      this.cdr.markForCheck();
    }
  }

  onMakeChange(): void {
    this.vehicleTypes = [];
    this.models = [];
    this.selectedVehicleType = '';
    if (this.selectedMakeId) {
      this.carService.getVehicleTypes(this.selectedMakeId).subscribe({
        next: (data) => {
          this.vehicleTypes = data;
          this.cdr.markForCheck();
        },
        error: () => {
          this.errorMessage = 'Failed to load vehicle types.';
          this.cdr.markForCheck();
        }
      });
    }
  }

  search(): void {
    if (!this.selectedMakeId || !this.selectedYear) {
      this.errorMessage = 'Please select a make and year.';
      return;
    }
    this.loading = true;
    this.errorMessage = '';
    this.models = [];

    this.carService.getModels(
      this.selectedMakeId,
      this.selectedYear,
      this.selectedVehicleType
    ).subscribe({
      next: (data) => {
        this.models = data;
        this.loading = false;
        if (data.length === 0) {
          this.errorMessage = 'No models found for the selected criteria.';
        }
        this.cdr.markForCheck();
      },
      error: () => {
        this.errorMessage = 'Failed to load models.';
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }
}

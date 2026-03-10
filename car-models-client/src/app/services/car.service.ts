import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Make } from '../models/make';
import { VehicleType } from '../models/vehicle-type';
import { CarModel } from '../models/car-model';

@Injectable({
  providedIn: 'root'
})
export class CarService {
  private baseUrl = 'http://localhost:5140/api/cars';

  constructor(private http: HttpClient) {}

  getAllMakes(): Observable<Make[]> {
    return this.http.get<Make[]>(`${this.baseUrl}/get-all-makes`);
  }

  getVehicleTypes(makeId: number): Observable<VehicleType[]> {
    return this.http.get<VehicleType[]>(`${this.baseUrl}/vehicletypes/${makeId}`);
  }

  getModels(makeId: number, year: number, vehicleType: string): Observable<CarModel[]> {
    let url = `${this.baseUrl}/get-car-models?makeId=${makeId}&year=${year}`;
    if (vehicleType) {
      url += `&vehicleType=${encodeURIComponent(vehicleType)}`;
    }
    return this.http.get<CarModel[]>(url);
  }
}

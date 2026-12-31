import { Injectable } from '@angular/core';

export interface JobApplication {
  id: number;
  name: string;
  username: string;
  email: string;
  age: number;
  position: string;
  qualification: string;
}

@Injectable({
  providedIn: 'root'
})
export class ApplicationService {
  private applications: JobApplication[] = [];
  private nextId = 1;

  addApplication(application: Omit<JobApplication, 'id'>): void {
    this.applications.push({
      id: this.nextId++,
      ...application
    });
  }

  getApplications(): JobApplication[] {
    return this.applications;
  }

  getApplicationById(id: number): JobApplication | undefined {
    return this.applications.find(app => app.id === id);
  }
}
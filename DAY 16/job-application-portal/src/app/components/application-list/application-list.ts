import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApplicationService } from '../../services/application';

@Component({
  selector: 'app-application-list',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './application-list.html',
  styleUrl: './application-list.css'
})
export class ApplicationList {
  constructor(public applicationService: ApplicationService) {}

  get applications() {
    return this.applicationService.getApplications();
  }
}
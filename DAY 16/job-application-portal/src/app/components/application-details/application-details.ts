import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import {
  ApplicationService,
  JobApplication
} from '../../services/application';

@Component({
  selector: 'app-application-details',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './application-details.html',
  styleUrl: './application-details.css'
})
export class ApplicationDetails implements OnInit {
  application?: JobApplication;

  constructor(
    private route: ActivatedRoute,
    private applicationService: ApplicationService
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.application = this.applicationService.getApplicationById(id);
  }
}
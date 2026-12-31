import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-home',
  imports: [],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home {

  hospitalName = 'MediCare Hospital';

  hospitalImage =
    'https://images.unsplash.com/photo-1586773860418-d37222d8fce3?w=1000';

  constructor(private router: Router) {}

  bookAppointment() {
    this.router.navigate(['/appointments']);
  }
}
import { Component, ViewChild } from '@angular/core';

import { CommonModule } from '@angular/common';

import { Appointment } from '../../models/appointment';

import { AppointmentForm } from '../appointment-form/appointment-form';

import { AppointmentList } from '../appointment-list/appointment-list';

import { AppointmentSummary } from '../appointment-summary/appointment-summary';

@Component({
  selector: 'app-appointments',
  imports: [
    CommonModule,
    AppointmentForm,
    AppointmentList,
    AppointmentSummary
  ],
  templateUrl: './appointments.html',
  styleUrl: './appointments.css'
})
export class Appointments {

  appointments: Appointment[] = [];

  @ViewChild(AppointmentForm)
  appointmentForm!: AppointmentForm;

  addAppointment(appointment: Appointment) {

    this.appointments = [
      ...this.appointments,
      appointment
    ];

  }

  cancelAppointment(id: number) {

    this.appointments = this.appointments.map(a => {

      if (a.id === id) {
        return { ...a, status: 'Cancelled' as const };
      }

      return a;

    });

  }

  clearForm() {
    this.appointmentForm.resetAppointmentForm();
  }

  focusPatientName() {
    this.appointmentForm.focusPatientName();
  }
}
import { DecimalPipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { CONTACT, FAQS, MODULES, PLANS, PREVIEW, STEPS } from './landing.content';

@Component({
  selector: 'app-landing',
  imports: [RouterLink, DecimalPipe],
  templateUrl: './landing.component.html',
  styleUrl: './landing.component.scss',
})
export class LandingComponent {
  readonly contact = CONTACT;
  readonly plans = PLANS;
  readonly modules = MODULES;
  readonly steps = STEPS;
  readonly faqs = FAQS;
  readonly preview = PREVIEW;
  readonly year = new Date().getFullYear();

  readonly menu = [
    { id: 'home', label: 'Home' },
    { id: 'features', label: 'Features' },
    { id: 'how', label: 'How it works' },
    { id: 'pricing', label: 'Pricing' },
    { id: 'faq', label: 'FAQ' },
    { id: 'contact', label: 'Contact' },
  ];

  readonly isSignedIn = toSignal(inject(AuthService).isAuthenticated$, {
    initialValue: false,
  });
  readonly menuOpen = signal(false);
  readonly activeTab = signal(PREVIEW[0].id);
  readonly activePreview = computed(
    () => PREVIEW.find((p) => p.id === this.activeTab()) ?? PREVIEW[0],
  );

  /** The plan the visitor picked; shown in the contact section. */
  readonly selectedPlan = signal('');
  readonly mailLink = computed(() => {
    const subject = this.selectedPlan()
      ? `Edugates ${this.selectedPlan()} plan`
      : 'Edugates enquiry';
    return `mailto:${CONTACT.email}?subject=${encodeURIComponent(subject)}`;
  });
  readonly telLink = `tel:${CONTACT.phone.replace(/\s/g, '')}`;

  // Scrolls in place: with <base href="/">, a plain "#id" link would leave /home.
  scrollTo(id: string) {
    this.menuOpen.set(false);
    document.getElementById(id)?.scrollIntoView({ behavior: 'smooth' });
  }

  choosePlan(name: string) {
    this.selectedPlan.set(name);
    this.scrollTo('contact');
  }
}

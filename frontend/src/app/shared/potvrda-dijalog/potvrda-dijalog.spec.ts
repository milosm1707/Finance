import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PotvrdaDijalog } from './potvrda-dijalog';

describe('PotvrdaDijalog', () => {
  let component: PotvrdaDijalog;
  let fixture: ComponentFixture<PotvrdaDijalog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PotvrdaDijalog],
    }).compileComponents();

    fixture = TestBed.createComponent(PotvrdaDijalog);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

import { ComponentFixture, TestBed } from '@angular/core/testing';

import { KategorijaDijalog } from './kategorija-dijalog';

describe('KategorijaDijalog', () => {
  let component: KategorijaDijalog;
  let fixture: ComponentFixture<KategorijaDijalog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [KategorijaDijalog],
    }).compileComponents();

    fixture = TestBed.createComponent(KategorijaDijalog);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

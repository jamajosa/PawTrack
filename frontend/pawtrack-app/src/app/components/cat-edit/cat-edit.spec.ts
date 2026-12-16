import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { CatEdit } from './cat-edit';

describe('CatEdit', () => {
  let component: CatEdit;
  let fixture: ComponentFixture<CatEdit>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CatEdit],
      providers: [provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(CatEdit);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

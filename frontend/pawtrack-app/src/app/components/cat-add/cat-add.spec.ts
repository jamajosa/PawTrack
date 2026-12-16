import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CatAdd } from './cat-add';

describe('CatAdd', () => {
  let component: CatAdd;
  let fixture: ComponentFixture<CatAdd>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CatAdd],
    }).compileComponents();

    fixture = TestBed.createComponent(CatAdd);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

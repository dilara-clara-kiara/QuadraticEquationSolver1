using Xunit;
using QuadraticEquationSolver;
using System;

namespace QuadraticEquationTests
{
    public class SolverTests
    {
        private readonly Solver _solver;

        public SolverTests()
        {
            _solver = new Solver();
        }

        [Theory]
        [InlineData(1, 0, 1)] // Delta < 0
        [InlineData(2, 4, 5)] 
        public void Solve_WhenDeltaLessThanZero_ShouldReturnZeroRoots(double a, double b, double c)
        {
            QuadraticResult result = _solver.Solve(a, b, c);
            Assert.Equal(0, result.RootCount);
            Assert.Null(result.Root1);
            Assert.Null(result.Root2);
        }

        [Theory]
        [InlineData(1, -2, 1, 1.0)] // Delta = 0
        [InlineData(1, 4, 4, -2.0)] 
        public void Solve_WhenDeltaEqualsZero_ShouldReturnOneRoot(double a, double b, double c, double expectedRoot)
        {
            QuadraticResult result = _solver.Solve(a, b, c);
            Assert.Equal(1, result.RootCount);
            Assert.Equal(expectedRoot, result.Root1.Value, precision: 4);
            Assert.Null(result.Root2);
        }

        [Theory]
        [InlineData(1, -5, 6, 3.0, 2.0)] // Delta > 0
        [InlineData(1, -1, -2, 2.0, -1.0)] 
        public void Solve_WhenDeltaGreaterThanZero_ShouldReturnTwoRoots(double a, double b, double c, double expectedRoot1, double expectedRoot2)
        {
            QuadraticResult result = _solver.Solve(a, b, c);
            Assert.Equal(2, result.RootCount);
            Assert.Contains(expectedRoot1, new[] { result.Root1.Value, result.Root2.Value });
            Assert.Contains(expectedRoot2, new[] { result.Root1.Value, result.Root2.Value });
        }
    }
}
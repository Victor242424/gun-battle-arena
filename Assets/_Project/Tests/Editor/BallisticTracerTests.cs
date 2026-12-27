using System.Collections.Generic;
using GunBattleArena.Ballistics;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GunBattleArena.Tests
{
    /// <summary>Traces through real colliders, placed far from anything in the open scene.</summary>
    public sealed class BallisticTracerTests
    {
        private const float Tolerance = 1f;
        private const float Muzzle = 1375.92f;
        private static readonly Vector3 Origin = new Vector3(500f, 500f, 500f);

        private readonly List<Object> created = new List<Object>();
        private readonly List<Impact> impacts = new List<Impact>();
        private BallisticMaterialData wood;

        [SetUp]
        public void SetUp()
        {
            impacts.Clear();

            // The field defaults are the wood values.
            wood = ScriptableObject.CreateInstance<BallisticMaterialData>();
            created.Add(wood);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (Object item in created)
            {
                Object.DestroyImmediate(item);
            }

            created.Clear();
        }

        /// <summary>A board whose near face is <paramref name="near"/> metres from the muzzle.</summary>
        private GameObject Board(float near, float thickness, float angle = 0f, bool withSurface = true)
        {
            GameObject board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            created.Add(board);
            board.transform.position = Origin + Vector3.forward * (near + thickness / 2f);
            board.transform.rotation = Quaternion.Euler(0f, angle, 0f);
            board.transform.localScale = new Vector3(2f, 2f, thickness);

            if (withSurface)
            {
                var serialized = new SerializedObject(board.AddComponent<BallisticSurface>());
                serialized.FindProperty("material").objectReferenceValue = wood;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            return board;
        }

        private Bullet Shoot(float length = 10f)
        {
            Physics.SyncTransforms();
            var bullet = new Bullet(Origin, Vector3.forward * 420f, 0.0156f, 1f);
            new BallisticTracer().TraceSegment(bullet, Origin + Vector3.forward * length,
                Physics.DefaultRaycastLayers, impacts);
            return bullet;
        }

        [Test]
        public void Board_IsPenetrated_AndThicknessIsMeasured()
        {
            Board(2f, 0.05f);

            Assert.AreEqual(1035.92f, Shoot().Energy, Tolerance);
            Assert.AreEqual(0.05f, Vector3.Distance(impacts[0].Entry, impacts[0].End), 0.001f);
        }

        [Test]
        public void ThickBoard_StopsTheBulletInside()
        {
            Board(2f, 0.3f);

            Bullet bullet = Shoot();

            Assert.IsFalse(bullet.IsAlive);
            Assert.AreEqual(2.2226f, bullet.Position.z - Origin.z, 0.001f);
        }

        [Test]
        public void AngledBoard_CostsMore()
        {
            Board(2f, 0.05f, 60f);

            Assert.AreEqual(735.92f, Shoot().Energy, Tolerance);
        }

        [Test]
        public void OverlappingBoards_CountSharedLengthOnce()
        {
            Board(2f, 0.1f);
            Board(2.05f, 0.1f);

            // Two surfaces plus 15 cm of wood.
            Assert.AreEqual(395.92f, Shoot().Energy, Tolerance);
        }

        [Test]
        public void SegmentEndingInside_FinishesOverlappingBoards()
        {
            Board(2f, 0.1f);
            Board(2.05f, 0.1f);

            Bullet bullet = Shoot(2.02f);

            Assert.AreEqual(395.92f, bullet.Energy, Tolerance);
            Assert.AreEqual(2.15f, bullet.Position.z - Origin.z, 0.001f);
        }

        /// <summary>Traces in short segments, as a physical bullet does.</summary>
        private Bullet ShootInSteps(params float[] ends)
        {
            Physics.SyncTransforms();
            var bullet = new Bullet(Origin, Vector3.forward * 420f, 0.0156f, 1f);
            var tracer = new BallisticTracer();
            foreach (float end in ends)
            {
                tracer.TraceSegment(bullet, Origin + Vector3.forward * end,
                    Physics.DefaultRaycastLayers, impacts);
            }

            return bullet;
        }

        [Test]
        public void SegmentEndingOnAFace_CountsTheBoardOnce()
        {
            Board(2f, 0.05f);

            Assert.AreEqual(1035.92f, ShootInSteps(1f, 2f, 3f).Energy, Tolerance);
            Assert.AreEqual(1, impacts.Count);
        }

        [Test]
        public void TouchingBoards_SplitAtTheSeam_AreBothCounted()
        {
            Board(2f, 0.1f);
            Board(2.1f, 0.1f);

            // Two surfaces plus 20 cm of wood.
            Assert.AreEqual(95.92f, ShootInSteps(2.1f, 4f).Energy, Tolerance);
            Assert.AreEqual(2, impacts.Count);
        }

        [Test]
        public void ColliderWithoutSurface_StopsTheBullet()
        {
            Board(2f, 0.05f, 0f, false);

            Assert.IsFalse(Shoot().IsAlive);
            Assert.AreEqual(Muzzle, impacts[0].EnergyIn, Tolerance);
        }
    }
}

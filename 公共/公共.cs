using EBA = System.ComponentModel.EditorBrowsableAttribute;
using EBS = System.ComponentModel.EditorBrowsableState;
using OSA = System.ObsoleteAttribute;

namespace RTY
{
    /// <summary>公共类库</summary>
    public static partial class CM
    {
        #region CodeRegion: Obsolete Functions
        private const System.String OEQ = "Equals已弃用", ORE = "ReferenceEquals已弃用";
        private static System.Exception TNSE (System.String S) => throw new System.NotSupportedException(S);
        /// <summary>Equals已弃用</summary><param name="A"></param><param name="B"></param><returns></returns>
        [EBA(EBS.Never), OSA(OEQ, true)]
        public static new void Equals (System.Object A, System.Object B) => throw TNSE(OEQ);
        /// <summary>ReferenceEquals已弃用</summary><param name="A"></param><param name="B"></param><returns></returns>
        [EBA(EBS.Never), OSA(ORE, true)]
        public static new void ReferenceEquals (System.Object A, System.Object B) => TNSE(ORE);
        #endregion
        /// <summary>样式</summary>
        public static partial class ST
        {
            /// <summary>Equals已弃用</summary><param name="A"></param><param name="B"></param><returns></returns>
            [EBA(EBS.Never), OSA(OEQ, true)]
            public static new void Equals (System.Object A, System.Object B) => throw TNSE(OEQ);
            /// <summary>ReferenceEquals已弃用</summary><param name="A"></param><param name="B"></param><returns></returns>
            [EBA(EBS.Never), OSA(ORE, true)]
            public static new void ReferenceEquals (System.Object A, System.Object B) => TNSE(ORE);
        }
        /// <summary>零值</summary>
        public static partial class ZV
        {
            #region CodeRegion: Obsolete Functions
            /// <summary>Equals已弃用</summary><param name="A"></param><param name="B"></param><returns></returns>
            [EBA(EBS.Never), OSA(OEQ, true)]
            public static new void Equals (System.Object A, System.Object B) => throw TNSE(OEQ);
            /// <summary>ReferenceEquals已弃用</summary><param name="A"></param><param name="B"></param><returns></returns>
            [EBA(EBS.Never), OSA(ORE, true)]
            public static new void ReferenceEquals (System.Object A, System.Object B) => TNSE(ORE);
            #endregion
        }
        /// <summary>转换</summary>f
        public static partial class CV
        {
            /// <summary>Equals已弃用</summary><param name="A"></param><param name="B"></param><returns></returns>
            [EBA(EBS.Never), OSA(OEQ, true)]
            public static new void Equals (System.Object A, System.Object B) => throw TNSE(OEQ);
            /// <summary>ReferenceEquals已弃用</summary><param name="A"></param><param name="B"></param><returns></returns>
            [EBA(EBS.Never), OSA(ORE, true)]
            public static new void ReferenceEquals (System.Object A, System.Object B) => TNSE(ORE);
        }
        /// <summary>数学</summary>
        public static partial class MT
        {
            /// <summary>Equals已弃用</summary><param name="A"></param><param name="B"></param><returns></returns>
            [EBA(EBS.Never), OSA(OEQ, true)]
            public static new void Equals (System.Object A, System.Object B) => throw TNSE(OEQ);
            /// <summary>ReferenceEquals已弃用</summary><param name="A"></param><param name="B"></param><returns></returns>
            [EBA(EBS.Never), OSA(ORE, true)]
            public static new void ReferenceEquals (System.Object A, System.Object B) => TNSE(ORE);
        }
        /// <summary>资源</summary>
        public static partial class RX
        {
            /// <summary>Equals已弃用</summary><param name="A"></param><param name="B"></param><returns></returns>
            [EBA(EBS.Never), OSA(OEQ, true)]
            public static new void Equals (System.Object A, System.Object B) => throw TNSE(OEQ);
            /// <summary>ReferenceEquals已弃用</summary><param name="A"></param><param name="B"></param><returns></returns>
            [EBA(EBS.Never), OSA(ORE, true)]
            public static new void ReferenceEquals (System.Object A, System.Object B) => TNSE(ORE);
        }
    }
}
